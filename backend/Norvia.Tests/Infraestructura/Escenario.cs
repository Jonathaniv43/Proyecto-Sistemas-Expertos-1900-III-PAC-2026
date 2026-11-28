using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Extensions.DependencyInjection;
using Norvia.Application.Common.Interfaces;
using Norvia.Domain.Entities.Acceso;
using Norvia.Domain.Entities.Empresas;
using Norvia.Domain.Entities.Catalogos;
using Norvia.Domain.Enums;

namespace Norvia.Tests.Infraestructura;

/// <summary>Una empresa de prueba con su administrador y una sesión abierta.</summary>
public sealed record EmpresaDePrueba(
    Guid EmpresaId, string IdEmpresaCifrado, Guid AdminVinculoId, string AdminEmail, HttpClient Cliente, CorreosCapturados Correos);

/// <summary>
/// Prepara datos y sesiones. Las empresas se crean directo en la base (con los servicios reales de hash y
/// cifrado) para no depender del registro público de HU-017; todo lo que se prueba se hace por HTTP.
/// Cada llamada usa correos y RTN únicos, así las pruebas no dependen unas de otras.
/// </summary>
public sealed class Escenario(NorviaApiFactory api)
{
    public const string PasswordAdmin = "Admin#Pruebas2026";

    public async Task<EmpresaDePrueba> CrearEmpresaAsync(string nombre, short? rubroId = null)
    {
        using var scope = api.Services.CreateScope();
        var hasher = scope.ServiceProvider.GetRequiredService<IHasherPassword>();
        var cifrador = scope.ServiceProvider.GetRequiredService<ICifradorEmpresaId>();

        var empresa = new Empresa { RazonSocial = $"{nombre} S. de R.L.", RTN = RtnUnico(), Estado = EstadoEmpresa.Activa, RubroId = rubroId };
        var persona = new Persona { PrimerNombre = "Admin", PrimerApellido = nombre };
        var acceso = new Acceso { Email = $"admin.{Guid.NewGuid():N}@pruebas.hn", Verificado = true };
        acceso.PasswordHash = hasher.Hashear(acceso, PasswordAdmin);
        var vinculo = new VinculoEmpresa
        {
            EmpresaId = empresa.Id, PersonaId = persona.Id, AccesoId = acceso.Id,
            RolId = Rol.AdminEmpresaId, Estado = EstadoVinculo.Activo
        };

        await using (var db = api.NuevoContexto(empresaId: null))
        {
            db.AddRange(empresa, persona, new Usuario { PersonaId = persona.Id }, acceso, vinculo);
            await db.SaveChangesAsync();
        }

        var idCifrado = cifrador.Cifrar(empresa.Id);
        var cliente = await ClienteEmpresaAsync(acceso.Email, PasswordAdmin, idCifrado);
        return new EmpresaDePrueba(empresa.Id, idCifrado, vinculo.Id, acceso.Email, cliente, api.Correos);
    }

    public async Task<HttpResponseMessage> LoginEmpresaAsync(string email, string password, string idEmpresa) =>
        await api.CreateClient().PostAsJsonAsync("/api/auth/login/empresa", new { email, password, idEmpresa });

    public async Task<HttpClient> ClienteEmpresaAsync(string email, string password, string idEmpresa)
    {
        var respuesta = await LoginEmpresaAsync(email, password, idEmpresa);
        respuesta.EnsureSuccessStatusCode();
        return await ConToken(respuesta);
    }

    public async Task<HttpClient> ClienteStaffAsync()
    {
        var respuesta = await api.CreateClient().PostAsJsonAsync("/api/auth/login/plataforma",
            new { email = NorviaApiFactory.StaffEmail, password = NorviaApiFactory.StaffPassword });
        respuesta.EnsureSuccessStatusCode();
        return await ConToken(respuesta);
    }

    public const string PasswordColaborador = "Temporal#2026";

    /// <summary>Agrega una persona con el rol indicado (HU-020), activa la cuenta con el código que le llegó por correo (si es nueva) y abre su sesión en esa empresa.</summary>
    public async Task<HttpClient> ClienteConRolAsync(EmpresaDePrueba empresa, string rolCodigo)
    {
        var email = $"{rolCodigo}.{Guid.NewGuid():N}@pruebas.hn";
        var r = await empresa.Cliente.PostAsJsonAsync("/api/vinculos", new
        {
            email, primerNombre = "Persona", primerApellido = "Prueba", rolCodigo
        });
        r.EnsureSuccessStatusCode();
        if ((await Json(r)).GetProperty("cuentaNueva").GetBoolean())
            await ActivarCuentaAsync(empresa, email, PasswordColaborador);
        return await ClienteEmpresaAsync(email, PasswordColaborador, empresa.IdEmpresaCifrado);
    }

    /// <summary>Agrega un colaborador con cuenta nueva usando la API (HU-020), la activa (si es nueva) y devuelve el id del vínculo.</summary>
    public static async Task<Guid> AgregarColaboradorAsync(EmpresaDePrueba empresa, string email)
    {
        var r = await empresa.Cliente.PostAsJsonAsync("/api/vinculos", new
        {
            email, primerNombre = "Colaborador", primerApellido = "Prueba", rolCodigo = "colaborador"
        });
        r.EnsureSuccessStatusCode();
        var json = await Json(r);
        if (json.GetProperty("cuentaNueva").GetBoolean())
            await ActivarCuentaAsync(empresa, email, PasswordColaborador);
        return json.GetProperty("id").GetGuid();
    }

    /// <summary>Agrega un responsable SST, activa su cuenta (si es nueva) y devuelve un cliente autenticado con ese rol.</summary>
    public async Task<HttpClient> ClienteResponsableSstAsync(EmpresaDePrueba empresa, string email)
    {
        var r = await empresa.Cliente.PostAsJsonAsync("/api/vinculos", new
        {
            email, primerNombre = "Responsable", primerApellido = "Sst", rolCodigo = "responsable_sst"
        });
        r.EnsureSuccessStatusCode();
        if ((await Json(r)).GetProperty("cuentaNueva").GetBoolean())
            await ActivarCuentaAsync(empresa, email, PasswordColaborador);
        return await ClienteEmpresaAsync(email, PasswordColaborador, empresa.IdEmpresaCifrado);
    }

    /// <summary>Toma el código de activación del correo capturado (test SMTP) y fija la contraseña definitiva.</summary>
    internal static async Task ActivarCuentaAsync(EmpresaDePrueba empresa, string email, string contrasenaNueva)
    {
        var correo = empresa.Correos.Para(email)[^1];
        var codigo = Regex.Match(correo.CuerpoHtml, @">(\d{6})<").Groups[1].Value;
        var r = await empresa.Cliente.PostAsJsonAsync("/api/auth/cuenta/verificar", new
        {
            email, codigo, contrasenaNueva, contrasenaNuevaRepetida = contrasenaNueva
        });
        r.EnsureSuccessStatusCode();
    }

    /// <summary>
    /// Crea un MultipartFormDataContent listo para POST /api/eventos (sin archivos adjuntos).
    /// <paramref name="fechaHoraEvento"/> es una cadena ISO 8601; si se omite se usa ahora − 15 min.
    /// </summary>
    public static MultipartFormDataContent FormReportarEvento(
        string tipo = "accidente",
        bool esGrave = false,
        string? fechaHoraEvento = null,
        string descripcion = "Prueba de evento",
        string? lugar = null,
        string? estadoEnfermedad = null)
    {
        var form = new MultipartFormDataContent();
        form.Add(new StringContent(tipo), "tipo");
        form.Add(new StringContent(esGrave ? "true" : "false"), "esGrave");
        form.Add(new StringContent(fechaHoraEvento ?? DateTime.UtcNow.AddMinutes(-15).ToString("O")), "fechaHoraEvento");
        form.Add(new StringContent(descripcion), "descripcion");
        if (lugar is not null) form.Add(new StringContent(lugar), "lugar");
        if (estadoEnfermedad is not null) form.Add(new StringContent(estadoEnfermedad), "estadoEnfermedad");
        return form;
    }

    /// <summary>Reporta un evento simple (sin archivos) y devuelve su Id.</summary>
    public static async Task<Guid> CrearEventoAsync(HttpClient cliente,
        string tipo = "accidente", bool esGrave = false, string? lugar = null,
        string? descripcion = null, string? estadoEnfermedad = null)
    {
        var form = FormReportarEvento(tipo, esGrave,
            descripcion: descripcion ?? "Prueba de evento",
            lugar: lugar, estadoEnfermedad: estadoEnfermedad);
        var r = await cliente.PostAsync("/api/eventos", form);
        r.EnsureSuccessStatusCode();
        return (await Json(r)).GetProperty("id").GetGuid();
    }

    public static async Task<JsonElement> Json(HttpResponseMessage r) =>
        JsonDocument.Parse(await r.Content.ReadAsStringAsync()).RootElement.Clone();

    private async Task<HttpClient> ConToken(HttpResponseMessage login)
    {
        var token = (await Json(login)).GetProperty("accessToken").GetString();
        var cliente = api.CreateClient();
        cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return cliente;
    }

    private static string RtnUnico() => string.Concat(Enumerable.Range(0, 14).Select(_ => Random.Shared.Next(10)));
}
