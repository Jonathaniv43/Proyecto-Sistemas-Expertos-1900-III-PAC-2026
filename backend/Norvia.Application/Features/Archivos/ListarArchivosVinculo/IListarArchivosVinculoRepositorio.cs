using Norvia.Application.Features.Archivos.Common.DTOs;

namespace Norvia.Application.Features.Archivos.ListarArchivosVinculo;

public interface IListarArchivosVinculoRepositorio
{
    Task<bool> ExisteVinculoAsync(Guid vinculoEmpresaId, CancellationToken ct);
    Task<short> RolDelVinculoAsync(Guid vinculoId, CancellationToken ct);
    Task<IReadOnlyList<ArchivoResponseDto>> ListarAsync(Guid vinculoEmpresaId, CancellationToken ct);
    Task<IReadOnlyList<ArchivoResponseDto>> ListarFotografiasAsync(Guid vinculoEmpresaId, CancellationToken ct);
}
