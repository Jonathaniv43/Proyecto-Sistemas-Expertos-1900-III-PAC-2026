namespace Norvia.Application.Features.Archivos.Common.DTOs;

public sealed record ListaArchivosResponseDto(
    bool PuedeSubir,
    IReadOnlyList<TipoPermitidoDto> TiposPermitidos,
    IReadOnlyList<ArchivoResponseDto> Archivos
);
