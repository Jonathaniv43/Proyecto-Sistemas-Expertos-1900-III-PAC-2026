using Norvia.Application.Common.CasosDeUso;
using Norvia.Application.Common.Interfaces;
using Norvia.Application.Common.Resultados;
using Norvia.Application.Features.Archivos.Common;
using Norvia.Application.Features.Archivos.Common.DTOs;

namespace Norvia.Application.Features.Archivos.ListarArchivosEvento;

/// <summary>
/// Lista las evidencias de un evento. Solo admin_empresa y responsable_sst pueden verlas
/// (protección del anonimato: el permiso de ruta ya bloquea colaborador/encuestado).
/// </summary>
public sealed class ListarArchivosEventoServicio(
    IListarArchivosEventoRepositorio repo,
    ITenantActual sesion) : IServicioCasoDeUso
{
    public async Task<Resultado<IReadOnlyList<ArchivoResponseDto>>> EjecutarAsync(
        Guid accidenteId, CancellationToken ct)
    {
        if (sesion.VinculoEmpresaId is null) return Errores.SinVinculo;

        if (!await repo.ExisteAccidenteAsync(accidenteId, ct))
            return Errores.RecursoNoEncontrado;

        return Resultado<IReadOnlyList<ArchivoResponseDto>>.Exito(
            await repo.ListarAsync(accidenteId, ct));
    }
}
