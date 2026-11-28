using Norvia.Application.Features.Archivos.Common.DTOs;
using Norvia.Domain.Enums;

namespace Norvia.Application.Features.Archivos.ListarTiposArchivo;

public interface IListarTiposArchivoRepositorio
{
    Task<IReadOnlyList<TipoPermitidoDto>> ListarActivosPorRecursoAsync(RecursoArchivo recurso, CancellationToken ct);
}
