namespace Norvia.Application.Features.Archivos.Common.DTOs;

public sealed record ArchivoResponseDto(
    Guid Id,
    string NombreOriginal,
    string TipoContenido,
    long TamanoBytes,
    DateTime FechaSubida,
    string CodigoTipoArchivo,
    bool Activo,
    bool PuedeDesactivar = false
);
