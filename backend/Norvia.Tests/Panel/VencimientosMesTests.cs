using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Norvia.Domain.Entities.Plan;
using Norvia.Domain.Enums;
using Norvia.Tests.Infraestructura;

namespace Norvia.Tests.Panel;

/// <summary>
/// HU-089: lo que vence en un mes. Las tareas abiertas con la fecha límite en el mes, si la empresa está obligada a tener
/// comisión (HU-028) y los recordatorios del reglamento (arts. 24 y 25.o), solo de la empresa de la sesión (HU-098).
/// </summary>
[Collection(ColeccionApi.Nombre)]
public sealed class VencimientosMesTests(NorviaApiFactory api)
{
    private const string Ruta = "/api/panel/vencimientos";
    private readonly Escenario _escenario = new(api);
    private static readonly DateOnly Hoy = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(-6));

    [Fact]
    public async Task Solo_las_abiertas_con_la_fecha_dentro_del_mes_ordenadas_por_fecha()
    {
        var (empresa, sst) = await EmpresaConResponsableAsync();
        var r = empresa.AdminVinculoId;
        // Febrero de un año bisiesto: el mes va del 1 al 29.
        var ultimo = await TareaAsync(empresa, EstadoTarea.EnProgreso, r, new DateOnly(2028, 2, 29), "Último día");
        var primero = await TareaAsync(empresa, EstadoTarea.Pendiente, r, new DateOnly(2028, 2, 1), "Primer día");
        var sinResponsable = await TareaAsync(empresa, EstadoTarea.Pendiente, null, new DateOnly(2028, 2, 15), "Sin responsable");
        await TareaAsync(empresa, EstadoTarea.Pendiente, r, new DateOnly(2028, 1, 31), "Mes anterior");
        await TareaAsync(empresa, EstadoTarea.Pendiente, r, new DateOnly(2028, 3, 1), "Mes siguiente");
        await TareaAsync(empresa, EstadoTarea.Completada, r, new DateOnly(2028, 2, 10), "Completada");
        await TareaAsync(empresa, EstadoTarea.Cancelada, r, new DateOnly(2028, 2, 10), "Cancelada");
        await TareaAsync(empresa, EstadoTarea.Pendiente, null, null, "Sin fecha");

        var json = await VencimientosAsync(sst, "2028-02");

        Assert.Equal("2028-02", json.GetProperty("mes").GetString());
        var tareas = json.GetProperty("tareas").EnumerateArray().ToList();
        Assert.Equal([primero, sinResponsable, ultimo], tareas.Select(t => t.GetProperty("id").GetGuid()));
        Assert.Equal(["2028-02-01", "2028-02-15", "2028-02-29"], tareas.Select(t => t.GetProperty("fechaLimite").GetString()));
        Assert.Equal(["pendiente", "pendiente", "en_progreso"], tareas.Select(t => t.GetProperty("estado").GetString()));
        Assert.All(tareas, t => Assert.False(t.GetProperty("vencida").GetBoolean()));

        var nombreAdmin = await NombreAsync(empresa, r);
        Assert.Equal(nombreAdmin, tareas[0].GetProperty("responsableNombre").GetString());
        Assert.Equal(JsonValueKind.Null, tareas[1].GetProperty("responsableNombre").ValueKind);
        Assert.Equal(["id", "titulo", "fechaLimite", "estado", "vencida", "responsableNombre"],
            tareas[0].EnumerateObject().Select(p => p.Name));
    }

    [Fact]
    public async Task Vencida_es_la_regla_de_mis_tareas_y_sin_mes_es_el_mes_en_curso_de_Honduras()
    {
        var (empresa, sst) = await EmpresaConResponsableAsync();
        var ayer = await TareaAsync(empresa, EstadoTarea.Pendiente, empresa.AdminVinculoId, Hoy.AddDays(-1), "Ayer");
        var hoy = await TareaAsync(empresa, EstadoTarea.EnProgreso, empresa.AdminVinculoId, Hoy, "Hoy");

        var actual = await VencimientosAsync(sst, null);
        var delMesDeAyer = await VencimientosAsync(sst, Mes(Hoy.AddDays(-1)));

        Assert.Equal(Mes(Hoy), actual.GetProperty("mes").GetString());
        Assert.False(Tarea(actual, hoy).GetProperty("vencida").GetBoolean()); // vence hoy: todavía no
        Assert.True(Tarea(delMesDeAyer, ayer).GetProperty("vencida").GetBoolean());
    }

    [Theory]
    [InlineData(null, "2030-11", null, new[] { "informe_anual" })]
    [InlineData(9, "2030-11", false, new[] { "informe_anual" })]
    [InlineData(9, "2030-10", false, new string[0])]
    [InlineData(10, "2030-10", true, new[] { "reunion_mensual_comision" })]
    [InlineData(10, "2030-11", true, new[] { "reunion_mensual_comision", "informe_anual" })]
    [InlineData(1000, "2030-12", true, new[] { "reunion_mensual_comision" })]
    public async Task Los_recordatorios_salen_de_la_comision_y_de_noviembre(
        int? trabajadores, string mes, bool? obligatoria, string[] recordatorios)
    {
        var (empresa, sst) = await EmpresaConResponsableAsync();
        await TrabajadoresAsync(empresa, trabajadores);

        var json = await VencimientosAsync(sst, mes);

        var comision = json.GetProperty("comisionObligatoria");
        Assert.Equal(obligatoria, comision.ValueKind == JsonValueKind.Null ? null : comision.GetBoolean());
        Assert.Equal(recordatorios, json.GetProperty("recordatorios").EnumerateArray().Select(x => x.GetString()));
    }

    [Theory]
    [InlineData("2026-13")]
    [InlineData("2026-00")]
    [InlineData("2026-1")]
    [InlineData("26-11")]
    [InlineData("2026-11-01")]
    [InlineData("2026/11")]
    [InlineData("noviembre")]
    [InlineData("0000-01")]
    [InlineData(" 2026-11")]
    public async Task Rechaza_un_mes_con_otro_formato(string mes)
    {
        var (_, sst) = await EmpresaConResponsableAsync();

        var r = await sst.GetAsync($"{Ruta}?mes={Uri.EscapeDataString(mes)}");

        Assert.Equal(HttpStatusCode.BadRequest, r.StatusCode);
        Assert.True((await Escenario.Json(r)).GetProperty("errors").TryGetProperty("Mes", out _));
    }

    [Fact]
    public async Task Solo_ve_las_tareas_y_la_comision_de_la_empresa_de_la_sesion()
    {
        var (empresaA, _) = await EmpresaConResponsableAsync();
        var (empresaB, sstB) = await EmpresaConResponsableAsync();
        await TrabajadoresAsync(empresaB, 50);
        var deB = await TareaAsync(empresaB, EstadoTarea.Pendiente, empresaB.AdminVinculoId, new DateOnly(2030, 5, 10), "De B");
        var deA = await TareaAsync(empresaA, EstadoTarea.Pendiente, null, new DateOnly(2030, 5, 20), "De A");

        var a = await VencimientosAsync(empresaA.Cliente, "2030-05"); // también el admin
        var b = await VencimientosAsync(sstB, "2030-05");

        Assert.Equal([deA], a.GetProperty("tareas").EnumerateArray().Select(t => t.GetProperty("id").GetGuid()));
        Assert.Equal(JsonValueKind.Null, a.GetProperty("comisionObligatoria").ValueKind);
        Assert.Empty(a.GetProperty("recordatorios").EnumerateArray());
        Assert.Equal([deB], b.GetProperty("tareas").EnumerateArray().Select(t => t.GetProperty("id").GetGuid()));
        Assert.True(b.GetProperty("comisionObligatoria").GetBoolean());
    }

    [Theory]
    [InlineData("colaborador")]
    [InlineData("encuestado")]
    public async Task Los_demas_roles_y_el_staff_no_lo_ven(string rol)
    {
        var empresa = await _escenario.CrearEmpresaAsync("Vencimientos", 1);
        var cliente = await _escenario.ClienteConRolAsync(empresa, rol);
        var staff = await _escenario.ClienteStaffAsync();

        Assert.Equal(HttpStatusCode.Forbidden, (await cliente.GetAsync(Ruta)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await staff.GetAsync(Ruta)).StatusCode);
    }

    // ---------- Apoyo ----------

    private static string Mes(DateOnly fecha) => fecha.ToString("yyyy-MM");

    private static JsonElement Tarea(JsonElement json, Guid id) =>
        json.GetProperty("tareas").EnumerateArray().Single(t => t.GetProperty("id").GetGuid() == id);

    private async Task<(EmpresaDePrueba Empresa, HttpClient Responsable)> EmpresaConResponsableAsync()
    {
        var empresa = await _escenario.CrearEmpresaAsync("Vencimientos", 1);
        return (empresa, await _escenario.ClienteConRolAsync(empresa, "responsable_sst"));
    }

    private static async Task<JsonElement> VencimientosAsync(HttpClient cliente, string? mes)
    {
        var r = await cliente.GetAsync(mes is null ? Ruta : $"{Ruta}?mes={mes}");
        r.EnsureSuccessStatusCode();
        return await Escenario.Json(r);
    }

    private async Task TrabajadoresAsync(EmpresaDePrueba empresa, int? trabajadores)
    {
        await using var db = api.NuevoContexto(empresaId: null);
        await db.Empresa.Where(e => e.Id == empresa.EmpresaId)
            .ExecuteUpdateAsync(s => s.SetProperty(e => e.TrabajadoresPermanentes, trabajadores));
    }

    private async Task<string> NombreAsync(EmpresaDePrueba empresa, Guid vinculoId)
    {
        await using var db = api.NuevoContexto(empresa.EmpresaId);
        var persona = await db.VinculoEmpresa.Where(v => v.Id == vinculoId).Select(v => v.Persona).SingleAsync();
        return persona.NombreCompleto;
    }

    private async Task<Guid> TareaAsync(EmpresaDePrueba empresa, EstadoTarea estado, Guid? responsable, DateOnly? fecha, string titulo)
    {
        await using var db = api.NuevoContexto(empresa.EmpresaId);
        var tarea = new Tarea
        {
            Titulo = titulo, Prioridad = 2, ResponsableId = responsable, FechaLimite = fecha, Estado = estado,
            CreadaPorId = empresa.AdminVinculoId, CompletadaEn = estado == EstadoTarea.Completada ? DateTime.UtcNow : null
        };
        db.Tarea.Add(tarea);
        await db.SaveChangesAsync();
        return tarea.Id;
    }
}
