using Norvia.Application.Common.CasosDeUso;
using Norvia.Application.Common.Interfaces;
using Norvia.Application.Common.Resultados;
using Norvia.Application.Features.Archivos.Common;
using Norvia.Application.Features.Archivos.Common.DTOs;
using Norvia.Domain.Entities.Acceso;

namespace Norvia.Application.Features.Archivos.ListarArchivosEvento;

/// <summary>
/// Lista las evidencias de un evento. Solo admin_empresa y responsable_sst pueden verlas
/// (protección del anonimato: el permiso de ruta ya bloquea colaborador/encuestado).
/// PuedeSubir siempre es false (Fase 2: solo quien reporta adjunta, y solo al reportar).
/// </summary>
public sealed class ListarArchivosEventoServicio(
    IListarArchivosEventoRepositorio repo,
    ITenantActual sesion) : IServicioCasoDeUso
{
    public async Task<Resultado<ListaArchivosResponseDto>> EjecutarAsync(
        Guid accidenteId, CancellationToken ct)
    {
        if (sesion.VinculoEmpresaId is not Guid vinculoId) return Errores.SinVinculo;

        if (!await repo.ExisteAccidenteAsync(accidenteId, ct))
            return Errores.RecursoNoEncontrado;

        var rolId = await repo.RolDelVinculoAsync(vinculoId, ct);
        var contexto = new ContextoArchivoEvento(accidenteId);
        var puedeDesactivar = ReglaDesactivarArchivo.PuedeDesactivar(contexto, rolId, vinculoId);

        var archivos = (await repo.ListarAsync(accidenteId, ct))
            .Select(a => a with { PuedeDesactivar = puedeDesactivar })
            .ToList();

        // TiposPermitidos vacío: nadie puede subir evidencias después del reporte.
        return new ListaArchivosResponseDto(false, [], archivos);
    }
}
