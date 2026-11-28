using Norvia.Application.Common.CasosDeUso;
using Norvia.Application.Common.Interfaces;
using Norvia.Application.Common.Resultados;
using Norvia.Application.Features.Archivos.Common;
using Norvia.Application.Features.Archivos.Common.DTOs;
using Norvia.Domain.Entities.Acceso;
using Norvia.Domain.Enums;

namespace Norvia.Application.Features.Archivos.ListarArchivosVinculo;

/// <summary>
/// Lista los archivos de un vínculo según la matriz de permisos:
/// Admin y responsable_sst ven todos. Colaborador y encuestado solo fotografías
/// de cualquier vínculo, pero su propio documento de identidad.
/// PuedeSubir: admin/sst siempre; colaborador/encuestado solo para su propio vínculo (Fase 2).
/// </summary>
public sealed class ListarArchivosVinculoServicio(
    IListarArchivosVinculoRepositorio repo,
    IArchivoValidatorRepositorio catalogoRepo,
    ITenantActual sesion) : IServicioCasoDeUso
{
    public async Task<Resultado<ListaArchivosResponseDto>> EjecutarAsync(
        Guid vinculoEmpresaId, CancellationToken ct)
    {
        if (sesion.VinculoEmpresaId is not Guid vinculoId) return Errores.SinVinculo;

        if (!await repo.ExisteVinculoAsync(vinculoEmpresaId, ct))
            return Errores.RecursoNoEncontrado;

        var rolId = await repo.RolDelVinculoAsync(vinculoId, ct);
        var puedeSubir = ReglaSubirArchivo.PuedeSubirEnVinculo(rolId, vinculoId, vinculoEmpresaId);
        var tipos = puedeSubir
            ? await catalogoRepo.ListarTiposActivosAsync(RecursoArchivo.Vinculo, ct)
            : [];

        var contexto = new ContextoArchivoVinculo(vinculoEmpresaId, false);
        var puedeDesactivar = ReglaDesactivarArchivo.PuedeDesactivar(contexto, rolId, vinculoId);

        IReadOnlyList<ArchivoResponseDto> archivosBase;
        if (rolId is Rol.ColaboradorId or Rol.EncuestadoId && vinculoEmpresaId != vinculoId)
        {
            // Pueden ver fotografías de cualquier vínculo, pero DNI solo el propio.
            archivosBase = await repo.ListarFotografiasAsync(vinculoEmpresaId, ct);
        }
        else
        {
            archivosBase = await repo.ListarAsync(vinculoEmpresaId, ct);
        }

        var archivos = archivosBase
            .Select(a => a with { PuedeDesactivar = puedeDesactivar })
            .ToList();

        return new ListaArchivosResponseDto(puedeSubir, tipos, archivos);
    }
}
