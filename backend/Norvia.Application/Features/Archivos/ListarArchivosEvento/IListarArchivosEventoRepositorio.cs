using Norvia.Application.Features.Archivos.Common.DTOs;

namespace Norvia.Application.Features.Archivos.ListarArchivosEvento;

public interface IListarArchivosEventoRepositorio
{
    Task<bool> ExisteAccidenteAsync(Guid accidenteId, CancellationToken ct);
    Task<short> RolDelVinculoAsync(Guid vinculoId, CancellationToken ct);
    Task<IReadOnlyList<ArchivoResponseDto>> ListarAsync(Guid accidenteId, CancellationToken ct);
}
