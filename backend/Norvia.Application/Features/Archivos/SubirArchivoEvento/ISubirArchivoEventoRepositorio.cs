using Norvia.Domain.Entities.Accidentes;
using Norvia.Domain.Entities.Archivos;

namespace Norvia.Application.Features.Archivos.SubirArchivoEvento;

public interface ISubirArchivoEventoRepositorio
{
    Task<Accidente?> BuscarAccidenteAsync(Guid accidenteId, CancellationToken ct);
    Task DesactivarArchivosAnterioresAsync(Guid accidenteId, Guid tipoArchivoId, CancellationToken ct);
    Task AgregarAsync(Archivo archivo, ArchivoAccidente enlace, CancellationToken ct);
}
