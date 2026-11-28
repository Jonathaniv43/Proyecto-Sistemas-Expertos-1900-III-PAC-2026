using Norvia.Application.Common.CasosDeUso;
using Norvia.Application.Common.Interfaces;
using Norvia.Application.Common.Resultados;
using Norvia.Application.Features.Archivos.Common;
using Norvia.Application.Features.Archivos.Common.DTOs;
using Norvia.Domain.Entities.Acceso;
using Norvia.Domain.Enums;

namespace Norvia.Application.Features.Archivos.ListarArchivosTarea;

public sealed class ListarArchivosTareaServicio(
    IListarArchivosTareaRepositorio repo,
    IArchivoValidatorRepositorio catalogoRepo,
    ITenantActual sesion) : IServicioCasoDeUso
{
    public async Task<Resultado<ListaArchivosResponseDto>> EjecutarAsync(
        Guid tareaId, CancellationToken ct)
    {
        if (sesion.VinculoEmpresaId is not Guid vinculoId) return Errores.SinVinculo;

        var tarea = await repo.BuscarTareaAsync(tareaId, ct);
        if (tarea is null) return Errores.RecursoNoEncontrado;

        var rolId = await repo.RolDelVinculoAsync(vinculoId, ct);
        if (rolId == Rol.ColaboradorId && tarea.ResponsableId != vinculoId)
            return Errores.TareaAjena;

        var contexto = new ContextoArchivoTarea(tareaId, tarea.ResponsableId, tarea.Estado == EstadoTarea.Completada);
        var puedeDesactivar = ReglaDesactivarArchivo.PuedeDesactivar(contexto, rolId, vinculoId);
        var puedeSubir = ReglaSubirArchivo.PuedeSubirEnTarea(rolId, vinculoId, tarea.ResponsableId, tarea.Estado);
        var tipos = puedeSubir
            ? await catalogoRepo.ListarTiposActivosAsync(RecursoArchivo.Tarea, ct)
            : [];

        var archivos = (await repo.ListarAsync(tareaId, ct))
            .Select(a => a with { PuedeDesactivar = puedeDesactivar })
            .ToList();

        return new ListaArchivosResponseDto(puedeSubir, tipos, archivos);
    }
}
