using Norvia.Domain.Entities.Archivos;
using Norvia.Domain.Entities.Plan;

namespace Norvia.Application.Features.Archivos.SubirArchivoTarea;

public interface ISubirArchivoTareaRepositorio
{
    Task<Tarea?> BuscarTareaAsync(Guid tareaId, CancellationToken ct);
    Task<short> RolDelVinculoAsync(Guid vinculoId, CancellationToken ct);
    Task DesactivarArchivosAnterioresAsync(Guid tareaId, Guid tipoArchivoId, CancellationToken ct);
    Task AgregarAsync(Archivo archivo, ArchivoTarea enlace, CancellationToken ct);
}
