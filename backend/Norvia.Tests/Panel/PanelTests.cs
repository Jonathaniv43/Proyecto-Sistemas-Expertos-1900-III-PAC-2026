using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Norvia.Domain.Entities.Catalogos;
using Norvia.Domain.Entities.Encuestas;
using Norvia.Domain.Entities.Plan;
using Norvia.Domain.Entities.Riesgos;
using Norvia.Domain.Enums;
using Norvia.Tests.Infraestructura;

namespace Norvia.Tests.Panel;

/// <summary>
/// HU-087: cifras del panel de avance calculadas al pedirlas (RN-52), solo de la empresa de la sesión (HU-098) y sin
/// datos de personas.
/// </summary>
[Collection(ColeccionApi.Nombre)]
public sealed class PanelTests(NorviaApiFactory api)
{
    private const string Ruta = "/api/panel";
    private readonly Escenario _escenario = new(api);
    private static readonly DateOnly Hoy = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(-6));

    [Fact]
    public async Task Riesgos_por_su_ultima_evaluacion_inicial_como_la_matriz()
    {
        var (empresa, sst) = await EmpresaConResponsableAsync();
        await EvaluadoAsync(sst, 1, 2);                                     // bajo
        await EvaluadoAsync(sst, 2, 3);                                     // medio
        var reevaluado = await EvaluadoAsync(sst, 1, 1);
        await EvaluarAsync(sst, reevaluado, 5, 5);                          // cuenta la última: crítico, sin control
        var conControl = await EvaluadoAsync(sst, 3, 4);                    // alto, con control y residual
        await ControlAsync(sst, conControl);
        (await sst.PostAsJsonAsync($"/api/riesgos/{conControl}/evaluaciones-residual", new { probabilidad = 1, severidad = 2 }))
            .EnsureSuccessStatusCode();
        await AgregarAsync(sst);                                            // sin evaluar
        await SugeridoAsync(empresa);                                       // no está en la matriz: no cuenta

        var r = (await PanelAsync(sst)).GetProperty("riesgos");

        var porNivel = r.GetProperty("porNivel");
        Assert.Equal((1, 1, 1, 1), (porNivel.GetProperty("bajo").GetInt32(), porNivel.GetProperty("medio").GetInt32(),
            porNivel.GetProperty("alto").GetInt32(), porNivel.GetProperty("critico").GetInt32()));
        Assert.Equal(1, r.GetProperty("sinEvaluar").GetInt32());
        Assert.Equal(1, r.GetProperty("altosSinControl").GetInt32());
        Assert.Equal(1, r.GetProperty("conEvaluacionResidual").GetInt32());
    }

    [Fact]
    public async Task El_plan_no_cuenta_las_canceladas_y_vencida_es_la_regla_de_mis_tareas()
    {
        var (empresa, sst) = await EmpresaConResponsableAsync();
        var r = empresa.AdminVinculoId;
        await TareaAsync(empresa, EstadoTarea.Pendiente, r, Hoy.AddDays(-1));    // vencida
        await TareaAsync(empresa, EstadoTarea.Pendiente, r, Hoy);                // vence hoy: todavía no
        await TareaAsync(empresa, EstadoTarea.Pendiente, null, null);            // sin fecha
        await TareaAsync(empresa, EstadoTarea.EnProgreso, r, Hoy.AddDays(-3));   // vencida
        await TareaAsync(empresa, EstadoTarea.Completada, r, Hoy.AddDays(-5));   // completada: nunca vencida
        await TareaAsync(empresa, EstadoTarea.Completada, r, Hoy.AddDays(2));
        await TareaAsync(empresa, EstadoTarea.Cancelada, r, Hoy.AddDays(-5));    // no cuenta

        var p = (await PanelAsync(sst)).GetProperty("plan");

        Assert.Equal(6, p.GetProperty("total").GetInt32());
        Assert.Equal(3, p.GetProperty("pendientes").GetInt32());
        Assert.Equal(1, p.GetProperty("enProgreso").GetInt32());
        Assert.Equal(2, p.GetProperty("completadas").GetInt32());
        Assert.Equal(2, p.GetProperty("vencidas").GetInt32());
        Assert.Equal(33, p.GetProperty("porcentajeCompletado").GetInt32()); // 2 de 6, redondeado
    }

    [Fact]
    public async Task Los_eventos_son_los_del_anio_de_Honduras_sin_los_descartados()
    {
        var (empresa, sst) = await EmpresaConResponsableAsync();
        await Escenario.CrearEventoAsync(sst, "accidente");
        await Escenario.CrearEventoAsync(sst, "accidente");
        var investigado = await Escenario.CrearEventoAsync(sst, "incidente");
        await Escenario.CrearEventoAsync(sst, "enfermedad_profesional", estadoEnfermedad: "sospechosa");
        var descartado = await Escenario.CrearEventoAsync(sst, "accidente");
        (await sst.PatchAsJsonAsync($"/api/eventos/{descartado}/descarte", new { })).EnsureSuccessStatusCode();
        // Primer minuto del año en Honduras (06:00 UTC del 1 de enero): cuenta. Un minuto antes es el año anterior.
        var inicioDelAnio = new DateTime(Hoy.Year, 1, 1, 6, 0, 0, DateTimeKind.Utc);
        var primero = await Escenario.CrearEventoAsync(sst, "condicion_insegura");
        var anterior = await Escenario.CrearEventoAsync(sst, "condicion_insegura");
        await using (var db = api.NuevoContexto(empresa.EmpresaId))
        {
            await db.Accidente.Where(a => a.Id == primero).ExecuteUpdateAsync(s => s.SetProperty(a => a.FechaHoraEvento, inicioDelAnio));
            await db.Accidente.Where(a => a.Id == anterior)
                .ExecuteUpdateAsync(s => s.SetProperty(a => a.FechaHoraEvento, inicioDelAnio.AddMinutes(-1)));
            await db.Accidente.Where(a => a.Id == investigado)
                .ExecuteUpdateAsync(s => s.SetProperty(a => a.Estado, EstadoAccidente.EnInvestigacion));
        }

        var e = (await PanelAsync(sst)).GetProperty("eventos");

        Assert.Equal(Hoy.Year, e.GetProperty("anio").GetInt32());
        var porTipo = e.GetProperty("porTipo");
        Assert.Equal(["accidente", "incidente", "enfermedad_profesional", "condicion_insegura"],
            porTipo.EnumerateObject().Select(p => p.Name));
        Assert.Equal([2, 1, 1, 1], porTipo.EnumerateObject().Select(p => p.Value.GetInt32()));
        Assert.Equal(4, e.GetProperty("abiertos").GetInt32());
        Assert.Equal(1, e.GetProperty("enInvestigacion").GetInt32());
    }

    [Fact]
    public async Task Documentos_vigentes_y_con_la_version_mas_reciente_en_borrador()
    {
        var (_, sst, plantilla) = await EmpresaConPlantillaAsync();
        var aprobado = await GenerarAsync(sst, plantilla, "Política aprobada");
        await AprobarAsync(sst, aprobado);
        var conVersionNueva = await GenerarAsync(sst, plantilla, "Política en revisión");
        await AprobarAsync(sst, conVersionNueva);
        (await sst.PostAsync($"/api/documentos/{conVersionNueva}/versiones", null)).EnsureSuccessStatusCode(); // vigente + borrador
        await GenerarAsync(sst, plantilla, "Procedimiento nuevo");                                             // solo borrador

        var d = (await PanelAsync(sst)).GetProperty("documentos");

        Assert.Equal(2, d.GetProperty("vigentes").GetInt32());
        Assert.Equal(2, d.GetProperty("enBorrador").GetInt32());
    }

    [Fact]
    public async Task Una_empresa_nueva_da_todo_en_cero_y_solo_cifras_sin_datos_de_personas()
    {
        var (_, sst) = await EmpresaConResponsableAsync();

        var json = await PanelAsync(sst);

        Assert.Equal(["generadoEn", "riesgos", "plan", "eventos", "documentos"], json.EnumerateObject().Select(p => p.Name));
        Assert.Equal(0, json.GetProperty("plan").GetProperty("total").GetInt32());
        Assert.Equal(0, json.GetProperty("plan").GetProperty("porcentajeCompletado").GetInt32());
        Assert.All(Numeros(json.GetProperty("riesgos")).Concat(Numeros(json.GetProperty("documentos"))), n => Assert.Equal(0, n));
        Assert.All(json.GetProperty("eventos").GetProperty("porTipo").EnumerateObject(), p => Assert.Equal(0, p.Value.GetInt32()));
        // Solo números (y la fecha del cálculo): ningún texto que pueda ser un nombre o un correo.
        Assert.DoesNotContain(Hojas(json).Skip(1), h => h.ValueKind == JsonValueKind.String);
    }

    [Fact]
    public async Task Solo_cuenta_la_empresa_de_la_sesion()
    {
        var (empresaA, sstA) = await EmpresaConResponsableAsync();
        var (empresaB, sstB) = await EmpresaConResponsableAsync();
        await EvaluadoAsync(sstB, 5, 5);
        await TareaAsync(empresaB, EstadoTarea.Pendiente, empresaB.AdminVinculoId, Hoy.AddDays(-1));
        await Escenario.CrearEventoAsync(sstB, "accidente");
        var (_, sstC, plantilla) = await EmpresaConPlantillaAsync();
        await AprobarAsync(sstC, await GenerarAsync(sstC, plantilla, "Política de C"));
        await EvaluadoAsync(sstA, 1, 1);

        var a = await PanelAsync(empresaA.Cliente); // también el admin
        var b = await PanelAsync(sstB);

        Assert.Equal(1, a.GetProperty("riesgos").GetProperty("porNivel").GetProperty("bajo").GetInt32());
        Assert.Equal(0, a.GetProperty("riesgos").GetProperty("porNivel").GetProperty("critico").GetInt32());
        Assert.Equal(0, a.GetProperty("plan").GetProperty("total").GetInt32());
        Assert.Equal(0, a.GetProperty("eventos").GetProperty("porTipo").GetProperty("accidente").GetInt32());
        Assert.Equal(0, a.GetProperty("documentos").GetProperty("vigentes").GetInt32());
        Assert.Equal(1, b.GetProperty("riesgos").GetProperty("porNivel").GetProperty("critico").GetInt32());
        Assert.Equal(1, b.GetProperty("plan").GetProperty("vencidas").GetInt32());
        Assert.Equal(1, b.GetProperty("eventos").GetProperty("porTipo").GetProperty("accidente").GetInt32());
        Assert.Equal(0, b.GetProperty("documentos").GetProperty("vigentes").GetInt32());
    }

    [Theory]
    [InlineData("colaborador")]
    [InlineData("encuestado")]
    public async Task Los_demas_roles_y_el_staff_no_ven_el_panel(string rol)
    {
        var empresa = await _escenario.CrearEmpresaAsync("Panel", 1);
        var cliente = await _escenario.ClienteConRolAsync(empresa, rol);
        var staff = await _escenario.ClienteStaffAsync();

        Assert.Equal(HttpStatusCode.Forbidden, (await cliente.GetAsync(Ruta)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await staff.GetAsync(Ruta)).StatusCode);
    }

    // ---------- Apoyo ----------

    private async Task<(EmpresaDePrueba Empresa, HttpClient Responsable)> EmpresaConResponsableAsync()
    {
        var empresa = await _escenario.CrearEmpresaAsync("Panel", 1);
        return (empresa, await _escenario.ClienteConRolAsync(empresa, "responsable_sst"));
    }

    private async Task<(EmpresaDePrueba Empresa, HttpClient Responsable, Guid Plantilla)> EmpresaConPlantillaAsync()
    {
        var (empresa, sst) = await EmpresaConResponsableAsync();
        var plantilla = new PlantillaDocumento
        {
            Codigo = $"pn_{Guid.NewGuid():N}"[..20], Titulo = "Plantilla del panel", TipoDocumento = TipoDocumento.Politica,
            Contenido = "# Política de {{RazonSocial}}\n\nLa empresa cumple el reglamento."
        };
        await using (var db = api.NuevoContexto(empresaId: null))
        {
            db.PlantillaDocumento.Add(plantilla);
            await db.SaveChangesAsync();
        }
        return (empresa, sst, plantilla.Id);
    }

    private static async Task<JsonElement> PanelAsync(HttpClient cliente)
    {
        var r = await cliente.GetAsync(Ruta);
        r.EnsureSuccessStatusCode();
        return await Escenario.Json(r);
    }

    private static async Task<Guid> AgregarAsync(HttpClient cliente)
    {
        var r = await cliente.PostAsJsonAsync("/api/riesgos", new { descripcionPeligro = $"Peligro {Guid.NewGuid():N}"[..20], actividad = "Planta" });
        r.EnsureSuccessStatusCode();
        return (await Escenario.Json(r)).GetProperty("id").GetGuid();
    }

    private static async Task EvaluarAsync(HttpClient cliente, Guid id, int probabilidad, int severidad) =>
        (await cliente.PostAsJsonAsync($"/api/riesgos/{id}/evaluaciones", new { probabilidad, severidad })).EnsureSuccessStatusCode();

    private static async Task<Guid> EvaluadoAsync(HttpClient cliente, int probabilidad, int severidad)
    {
        var id = await AgregarAsync(cliente);
        await EvaluarAsync(cliente, id, probabilidad, severidad);
        return id;
    }

    private static async Task ControlAsync(HttpClient cliente, Guid id) =>
        (await cliente.PostAsJsonAsync($"/api/riesgos/{id}/controles", new { tipo = "ingenieria", descripcion = "Guarda" })).EnsureSuccessStatusCode();

    private async Task SugeridoAsync(EmpresaDePrueba empresa)
    {
        var peligro = new Peligro { Codigo = $"p{Guid.NewGuid():N}"[..20], Nombre = "Sugerido", Clasificacion = ClasificacionPeligro.Fisico };
        await using (var global = api.NuevoContexto(empresaId: null))
        {
            global.Peligro.Add(peligro);
            await global.SaveChangesAsync();
        }
        await using var db = api.NuevoContexto(empresa.EmpresaId);
        var encuesta = new Encuesta { Titulo = "Diagnóstico", Estado = EstadoEncuesta.Publicada, CreadaPorId = empresa.AdminVinculoId };
        db.Encuesta.Add(encuesta);
        db.RiesgoEmpresa.Add(new RiesgoEmpresa { PeligroId = peligro.Id, EncuestaId = encuesta.Id, Estado = EstadoRiesgo.Sugerido });
        await db.SaveChangesAsync();
    }

    private async Task TareaAsync(EmpresaDePrueba empresa, EstadoTarea estado, Guid? responsable, DateOnly? fecha)
    {
        await using var db = api.NuevoContexto(empresa.EmpresaId);
        db.Tarea.Add(new Tarea
        {
            Titulo = $"Tarea {Guid.NewGuid():N}"[..20], Prioridad = 2, ResponsableId = responsable, FechaLimite = fecha, Estado = estado,
            CreadaPorId = empresa.AdminVinculoId, CompletadaEn = estado == EstadoTarea.Completada ? DateTime.UtcNow : null
        });
        await db.SaveChangesAsync();
    }

    private static async Task<Guid> GenerarAsync(HttpClient cliente, Guid plantilla, string titulo)
    {
        var r = await cliente.PostAsJsonAsync("/api/documentos/generacion", new { plantillaDocumentoId = plantilla, titulo });
        r.EnsureSuccessStatusCode();
        return (await Escenario.Json(r)).GetProperty("id").GetGuid();
    }

    private static async Task AprobarAsync(HttpClient cliente, Guid id) =>
        (await cliente.PostAsync($"/api/documentos/{id}/aprobacion", null)).EnsureSuccessStatusCode();

    private static IEnumerable<int> Numeros(JsonElement e) =>
        Hojas(e).Where(h => h.ValueKind == JsonValueKind.Number).Select(h => h.GetInt32());

    /// <summary>Los valores sueltos del JSON, en orden de aparición.</summary>
    private static IEnumerable<JsonElement> Hojas(JsonElement e) => e.ValueKind switch
    {
        JsonValueKind.Object => e.EnumerateObject().SelectMany(p => Hojas(p.Value)),
        JsonValueKind.Array => e.EnumerateArray().SelectMany(Hojas),
        _ => [e]
    };
}
