using Norvia.Application.Common.CasosDeUso;
using Norvia.Application.Common.Interfaces;
using Norvia.Application.Common.Resultados;
using Norvia.Application.Features.Archivos.Common;
using Norvia.Application.Features.Archivos.Common.DTOs;
using Norvia.Domain.Entities.Acceso;

namespace Norvia.Application.Features.Archivos.ListarArchivosTarea;

public sealed class ListarArchivosTareaServicio(
    IListarArchivosTareaRepositorio repo,
    ITenantActual sesion) : IServicioCasoDeUso
{
    public async Task<Resultado<IReadOnlyList<ArchivoResponseDto>>> EjecutarAsync(
        Guid tareaId, CancellationToken ct)
    {
        if (sesion.VinculoEmpresaId is not Guid vinculoId) return Errores.SinVinculo;

        var tarea = await repo.BuscarTareaAsync(tareaId, ct);
        if (tarea is null) return Errores.RecursoNoEncontrado;

        var rolId = await repo.RolDelVinculoAsync(vinculoId, ct);
        if (rolId == Rol.ColaboradorId && tarea.ResponsableId != vinculoId)
            return Errores.TareaAjena;

        return Resultado<IReadOnlyList<ArchivoResponseDto>>.Exito(
            await repo.ListarAsync(tareaId, ct));
    }
}
