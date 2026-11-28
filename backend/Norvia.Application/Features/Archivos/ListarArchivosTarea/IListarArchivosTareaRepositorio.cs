using Norvia.Application.Features.Archivos.Common.DTOs;
using Norvia.Domain.Entities.Plan;

namespace Norvia.Application.Features.Archivos.ListarArchivosTarea;

public interface IListarArchivosTareaRepositorio
{
    Task<Tarea?> BuscarTareaAsync(Guid tareaId, CancellationToken ct);
    Task<short> RolDelVinculoAsync(Guid vinculoId, CancellationToken ct);
    Task<IReadOnlyList<ArchivoResponseDto>> ListarAsync(Guid tareaId, CancellationToken ct);
}
