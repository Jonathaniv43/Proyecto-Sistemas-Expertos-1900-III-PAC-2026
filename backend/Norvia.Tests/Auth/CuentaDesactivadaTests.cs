using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Norvia.Tests.Infraestructura;

namespace Norvia.Tests.Auth;

/// <summary>HU-018: una cuenta desactivada (Usuario.Activo = false) no inicia sesión ni renueva la que tenía.</summary>
[Collection(ColeccionApi.Nombre)]
public sealed class CuentaDesactivadaTests(NorviaApiFactory api)
{
    private readonly Escenario _escenario = new(api);

    private async Task DesactivarUsuarioAsync(Guid empresaId)
    {
        await using var db = api.NuevoContexto(empresaId: null);
        var personaId = await db.VinculoEmpresa.IgnoreQueryFilters()
            .Where(v => v.EmpresaId == empresaId).Select(v => v.PersonaId).SingleAsync();
        await db.Usuario.Where(u => u.PersonaId == personaId)
            .ExecuteUpdateAsync(s => s.SetProperty(u => u.Activo, false));
    }

    [Fact]
    public async Task Cuenta_desactivada_no_inicia_sesion_y_recibe_el_mismo_mensaje_generico()
    {
        var empresa = await _escenario.CrearEmpresaAsync("CuentaInactiva");
        await DesactivarUsuarioAsync(empresa.EmpresaId);

        var r = await _escenario.LoginEmpresaAsync(empresa.AdminEmail, Escenario.PasswordAdmin, empresa.IdEmpresaCifrado);

        Assert.Equal(HttpStatusCode.Unauthorized, r.StatusCode);
        var json = await Escenario.Json(r);
        Assert.Equal("auth.credenciales_invalidas", json.GetProperty("codigo").GetString());
    }

    [Fact]
    public async Task Cuenta_desactivada_pierde_la_sesion_al_renovar()
    {
        var empresa = await _escenario.CrearEmpresaAsync("CuentaInactivaRefresh");
        var cliente = api.CreateClientConCookies();
        var login = await cliente.PostAsJsonAsync("/api/auth/login/empresa",
            new { email = empresa.AdminEmail, password = Escenario.PasswordAdmin, idEmpresa = empresa.IdEmpresaCifrado });
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        Assert.False((await Escenario.Json(login)).TryGetProperty("refreshToken", out _));
        await DesactivarUsuarioAsync(empresa.EmpresaId);

        var r = await cliente.PostAsync("/api/auth/refresh", content: null);

        Assert.Equal(HttpStatusCode.Unauthorized, r.StatusCode);
    }
}
