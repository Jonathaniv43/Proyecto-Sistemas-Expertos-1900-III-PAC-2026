using Norvia.Application.Features.Archivos.Common.DTOs;
using Norvia.Domain.Entities.Catalogos;
using Norvia.Domain.Enums;

namespace Norvia.Application.Features.Archivos.Common;

public interface IArchivoValidatorRepositorio
{
    Task<TipoArchivoCatalogo?> BuscarTipoArchivoAsync(string codigo, CancellationToken ct);
    Task<IReadOnlyList<TipoPermitidoDto>> ListarTiposActivosAsync(RecursoArchivo recurso, CancellationToken ct);
}
