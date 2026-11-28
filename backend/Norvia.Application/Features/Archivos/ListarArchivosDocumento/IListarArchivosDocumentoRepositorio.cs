using Norvia.Application.Features.Archivos.Common.DTOs;

namespace Norvia.Application.Features.Archivos.ListarArchivosDocumento;

public interface IListarArchivosDocumentoRepositorio
{
    Task<bool> ExisteDocumentoAsync(Guid documentoId, CancellationToken ct);
    Task<bool> DocumentoEstaVigenteAsync(Guid documentoId, CancellationToken ct);
    Task<bool> DocumentoTieneVersionBorradorAsync(Guid documentoId, CancellationToken ct);
    Task<short> RolDelVinculoAsync(Guid vinculoId, CancellationToken ct);
    Task<IReadOnlyList<ArchivoResponseDto>> ListarAsync(Guid documentoId, CancellationToken ct);
}
