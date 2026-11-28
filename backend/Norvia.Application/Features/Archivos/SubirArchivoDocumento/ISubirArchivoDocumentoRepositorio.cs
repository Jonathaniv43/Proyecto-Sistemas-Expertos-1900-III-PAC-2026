using Norvia.Domain.Entities.Archivos;
using Norvia.Domain.Entities.Documentos;

namespace Norvia.Application.Features.Archivos.SubirArchivoDocumento;

public interface ISubirArchivoDocumentoRepositorio
{
    Task<Documento?> BuscarDocumentoAsync(Guid documentoId, CancellationToken ct);
    Task DesactivarArchivosAnterioresAsync(Guid documentoId, Guid tipoArchivoId, CancellationToken ct);
    Task AgregarAsync(Archivo archivo, ArchivoDocumento enlace, CancellationToken ct);
}
