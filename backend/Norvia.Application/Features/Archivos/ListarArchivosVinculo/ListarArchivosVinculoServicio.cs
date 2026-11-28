using Norvia.Application.Common.CasosDeUso;
using Norvia.Application.Common.Interfaces;
using Norvia.Application.Common.Resultados;
using Norvia.Application.Features.Archivos.Common;
using Norvia.Application.Features.Archivos.Common.DTOs;
using Norvia.Domain.Entities.Acceso;

namespace Norvia.Application.Features.Archivos.ListarArchivosVinculo;

/// <summary>
/// Lista los archivos de un vínculo según la matriz de permisos:
/// Admin y responsable_sst ven todos. Colaborador y encuestado solo ven fotografías
/// de cualquier vínculo, pero su propio documento de identidad.
/// </summary>
public sealed class ListarArchivosVinculoServicio(
    IListarArchivosVinculoRepositorio repo,
    ITenantActual sesion) : IServicioCasoDeUso
{
    public async Task<Resultado<IReadOnlyList<ArchivoResponseDto>>> EjecutarAsync(
        Guid vinculoEmpresaId, CancellationToken ct)
    {
        if (sesion.VinculoEmpresaId is not Guid vinculoId) return Errores.SinVinculo;

        if (!await repo.ExisteVinculoAsync(vinculoEmpresaId, ct))
            return Errores.RecursoNoEncontrado;

        var rolId = await repo.RolDelVinculoAsync(vinculoId, ct);
        if (rolId is Rol.ColaboradorId or Rol.EncuestadoId)
        {
            // Pueden ver fotografías de cualquier vínculo, pero DNI solo el propio.
            if (vinculoEmpresaId != vinculoId)
                return Resultado<IReadOnlyList<ArchivoResponseDto>>.Exito(
                    await repo.ListarFotografiasAsync(vinculoEmpresaId, ct));
        }

        return Resultado<IReadOnlyList<ArchivoResponseDto>>.Exito(
            await repo.ListarAsync(vinculoEmpresaId, ct));
    }
}
