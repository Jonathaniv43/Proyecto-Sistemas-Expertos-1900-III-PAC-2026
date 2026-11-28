using Norvia.Application.Features.Archivos.Common;
using Norvia.Domain.Entities.Archivos;

namespace Norvia.Application.Features.Archivos.ObtenerUrlDescarga;

public interface IObtenerUrlDescargaRepositorio
{
    Task<Archivo?> BuscarArchivoAsync(Guid archivoId, CancellationToken ct);
    Task<short> RolDelVinculoAsync(Guid vinculoId, CancellationToken ct);
    Task<ContextoArchivo?> ObtenerContextoAsync(Guid archivoId, CancellationToken ct);
}
