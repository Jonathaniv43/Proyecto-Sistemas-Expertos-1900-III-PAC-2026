using Norvia.Domain.Entities.Acceso;
using Norvia.Domain.Entities.Archivos;

namespace Norvia.Application.Features.Archivos.SubirArchivoVinculo;

public interface ISubirArchivoVinculoRepositorio
{
    Task<VinculoEmpresa?> BuscarVinculoAsync(Guid vinculoId, CancellationToken ct);
    Task<short> RolDelVinculoAsync(Guid vinculoId, CancellationToken ct);
    Task DesactivarArchivosAnterioresAsync(Guid vinculoEmpresaId, Guid tipoArchivoId, CancellationToken ct);
    Task AgregarAsync(Archivo archivo, ArchivoVinculo enlace, CancellationToken ct);
}
