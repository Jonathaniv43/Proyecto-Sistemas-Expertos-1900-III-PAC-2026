using Norvia.Domain.Entities.Catalogos;

namespace Norvia.Application.Features.Archivos.Common;

public interface IArchivoValidatorRepositorio
{
    Task<TipoArchivoCatalogo?> BuscarTipoArchivoAsync(string codigo, CancellationToken ct);
}
