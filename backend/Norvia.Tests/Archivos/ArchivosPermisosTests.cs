using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Norvia.Domain.Entities.Catalogos;
using Norvia.Domain.Entities.Plan;
using Norvia.Tests.Infraestructura;

namespace Norvia.Tests.Archivos;

/// <summary>
/// Verifica la matriz de permisos de archivos (D14, plan-almacenamiento.md):
/// el middleware bloquea en la ruta; el servicio aplica la autorización fina por rol.
/// Usa AlmacenamientoFalso (en memoria) para no necesitar MinIO.
/// </summary>
[Collection(ColeccionApi.Nombre)]
public sealed class ArchivosPermisosTests(NorviaApiFactory api)
{
    private readonly Escenario _escenario = new(api);

    // ─── Helper: archivo mínimo en memoria ───────────────────────────────────

    private static MultipartFormDataContent FormArchivoPdf(string codigoTipo)
    {
        var form = new MultipartFormDataContent();
        // PDF mínimo válido (4 bytes del encabezado %PDF + padding)
        var bytes = new byte[] { 0x25, 0x50, 0x44, 0x46, 0x2D, 0x31, 0x2E, 0x30, 0x20, 0x0A, 0x0A, 0x0A };
        form.Add(new ByteArrayContent(bytes) { Headers = { ContentType = new("application/pdf") } }, "archivo", "prueba.pdf");
        form.Add(new StringContent(codigoTipo), "codigoTipoArchivo");
        return form;
    }

    private static async Task<Guid> CrearTareaAsync(NorviaApiFactory api, Guid empresaId, Guid creadaPorId)
    {
        await using var db = api.NuevoContexto(empresaId);
        var tarea = new Tarea
        {
            EmpresaId = empresaId,
            Titulo = "Tarea de prueba archivos",
            Prioridad = 2,
            CreadaPorId = creadaPorId,
        };
        db.Tarea.Add(tarea);
        await db.SaveChangesAsync();
        return tarea.Id;
    }

    private static async Task<Guid> ObtenerTipoIdAsync(NorviaApiFactory api, string codigo)
    {
        await using var db = api.NuevoContexto(null);
        return await db.TipoArchivo.Where(t => t.Codigo == codigo).Select(t => t.Id).SingleAsync();
    }

    // ─── Permisos de ruta: encuestado no puede subir evidencia de tarea ──────

    [Fact]
    public async Task Encuestado_no_puede_subir_evidencia_de_tarea()
    {
        var empresa = await _escenario.CrearEmpresaAsync("Arch-Enc");
        var encuestado = await _escenario.ClienteConRolAsync(empresa, "encuestado");
        var tareaId = await CrearTareaAsync(api, empresa.EmpresaId, empresa.AdminVinculoId);

        var r = await encuestado.PostAsync(
            $"/api/plan-trabajo/tareas/{tareaId}/archivos",
            FormArchivoPdf(TipoArchivoCatalogo.CodigoEvidenciaTarea));

        Assert.Equal(HttpStatusCode.Forbidden, r.StatusCode);
    }

    // ─── Permisos de ruta: encuestado no puede subir evidencia de evento ─────

    [Fact]
    public async Task No_existe_endpoint_separado_para_subir_evidencia_a_evento()
    {
        // Fase 2: las evidencias solo se adjuntan en el POST multipart inicial del evento.
        // No hay POST /api/eventos/{id}/evidencias; cualquier intento devuelve 405.
        var empresa = await _escenario.CrearEmpresaAsync("Arch-EvtCol");
        var colaborador = await _escenario.ClienteConRolAsync(empresa, "colaborador");

        var rEvento = await empresa.Cliente.PostAsync("/api/eventos",
            Escenario.FormReportarEvento(tipo: "accidente", descripcion: "Golpe leve."));
        rEvento.EnsureSuccessStatusCode();
        var eventoId = (await Escenario.Json(rEvento)).GetProperty("id").GetGuid();

        var r = await colaborador.PostAsync(
            $"/api/eventos/{eventoId}/evidencias",
            FormArchivoPdf(TipoArchivoCatalogo.CodigoEvidenciaEvento));

        Assert.Equal(HttpStatusCode.MethodNotAllowed, r.StatusCode);
    }

    // ─── Encuestado no puede desactivar archivos (ruta) ──────────────────────

    [Fact]
    public async Task Encuestado_no_puede_desactivar_archivo()
    {
        var empresa = await _escenario.CrearEmpresaAsync("Arch-DesEnc");
        var encuestado = await _escenario.ClienteConRolAsync(empresa, "encuestado");

        var r = await encuestado.PatchAsJsonAsync(
            $"/api/archivos/{Guid.NewGuid()}/estado", new { });

        Assert.Equal(HttpStatusCode.Forbidden, r.StatusCode);
    }

    // ─── Admin puede subir y listar archivos de tarea ────────────────────────

    [Fact]
    public async Task Admin_puede_subir_y_listar_evidencias_de_tarea()
    {
        var empresa = await _escenario.CrearEmpresaAsync("Arch-Admin");
        var tareaId = await CrearTareaAsync(api, empresa.EmpresaId, empresa.AdminVinculoId);

        var rSubir = await empresa.Cliente.PostAsync(
            $"/api/plan-trabajo/tareas/{tareaId}/archivos",
            FormArchivoPdf(TipoArchivoCatalogo.CodigoEvidenciaTarea));
        Assert.Equal(HttpStatusCode.Created, rSubir.StatusCode);

        var rListar = await empresa.Cliente.GetAsync(
            $"/api/plan-trabajo/tareas/{tareaId}/archivos");
        Assert.Equal(HttpStatusCode.OK, rListar.StatusCode);

        var lista = await Escenario.Json(rListar);
        Assert.True(lista.GetProperty("archivos").GetArrayLength() > 0);
    }

    // ─── Colaborador sin tarea asignada no puede subir evidencia ─────────────

    [Fact]
    public async Task Colaborador_sin_asignacion_no_puede_subir_evidencia_de_tarea_ajena()
    {
        var empresa = await _escenario.CrearEmpresaAsync("Arch-ColAjen");
        var colaborador = await _escenario.ClienteConRolAsync(empresa, "colaborador");
        // Tarea sin responsable asignado (ResponsableId = null)
        var tareaId = await CrearTareaAsync(api, empresa.EmpresaId, empresa.AdminVinculoId);

        var r = await colaborador.PostAsync(
            $"/api/plan-trabajo/tareas/{tareaId}/archivos",
            FormArchivoPdf(TipoArchivoCatalogo.CodigoEvidenciaTarea));

        // Fine-grained: 403 Forbidden porque la tarea no es del colaborador
        Assert.Equal(HttpStatusCode.Forbidden, r.StatusCode);
    }

    // ─── Aislamiento: URL de descarga de otra empresa responde 404 ───────────

    [Fact]
    public async Task Url_descarga_de_archivo_de_otra_empresa_responde_404()
    {
        var a = await _escenario.CrearEmpresaAsync("Arch-DescA");
        var b = await _escenario.CrearEmpresaAsync("Arch-DescB");
        var tareaId = await CrearTareaAsync(api, a.EmpresaId, a.AdminVinculoId);

        // Admin A sube un archivo
        var rSubir = await a.Cliente.PostAsync(
            $"/api/plan-trabajo/tareas/{tareaId}/archivos",
            FormArchivoPdf(TipoArchivoCatalogo.CodigoEvidenciaTarea));
        rSubir.EnsureSuccessStatusCode();
        var archivoId = (await Escenario.Json(rSubir)).GetProperty("id").GetGuid();

        // Admin B intenta descargarlo
        var r = await b.Cliente.GetAsync($"/api/archivos/{archivoId}/descarga");
        Assert.Equal(HttpStatusCode.NotFound, r.StatusCode);
    }

    // ─── Admin puede subir foto de vínculo, encuestado solo la propia ────────

    [Fact]
    public async Task Admin_puede_subir_foto_de_cualquier_vinculo()
    {
        var empresa = await _escenario.CrearEmpresaAsync("Arch-FotoAdm");
        var emailCol = $"colab.{Guid.NewGuid():N}@pruebas.hn";
        var colVinculoId = await Escenario.AgregarColaboradorAsync(empresa, emailCol);

        using var form = new MultipartFormDataContent();
        var imgBytes = new byte[12];
        // WebP magic bytes: RIFF....WEBP
        imgBytes[0] = 0x52; imgBytes[1] = 0x49; imgBytes[2] = 0x46; imgBytes[3] = 0x46;
        imgBytes[8] = 0x57; imgBytes[9] = 0x45; imgBytes[10] = 0x42; imgBytes[11] = 0x50;
        form.Add(new ByteArrayContent(imgBytes) { Headers = { ContentType = new("image/webp") } }, "archivo", "foto.webp");
        form.Add(new StringContent(TipoArchivoCatalogo.CodigoFotografia), "codigoTipoArchivo");

        var r = await empresa.Cliente.PostAsync(
            $"/api/vinculos/{colVinculoId}/archivos", form);

        Assert.Equal(HttpStatusCode.Created, r.StatusCode);
    }

    // ─── Tipo de archivo incorrecto para el recurso da 400 ───────────────────

    [Fact]
    public async Task Codigo_tipo_archivo_incorrecto_para_tarea_da_400()
    {
        var empresa = await _escenario.CrearEmpresaAsync("Arch-TipoMal");
        var tareaId = await CrearTareaAsync(api, empresa.EmpresaId, empresa.AdminVinculoId);

        // evidencia_evento no es válida para tarea
        var r = await empresa.Cliente.PostAsync(
            $"/api/plan-trabajo/tareas/{tareaId}/archivos",
            FormArchivoPdf(TipoArchivoCatalogo.CodigoEvidenciaEvento));

        Assert.Equal(HttpStatusCode.BadRequest, r.StatusCode);
    }
}
