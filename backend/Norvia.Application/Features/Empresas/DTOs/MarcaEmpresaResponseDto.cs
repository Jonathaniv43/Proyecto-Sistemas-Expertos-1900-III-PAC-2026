namespace Norvia.Application.Features.Empresas.DTOs;

/// <summary>
/// Color y logos vigentes de la empresa (HU-121, D31). <c>ColorMarca</c> nulo = tema de Norvia. La escala de tonos
/// no viaja: la calcula la web con este color.
/// </summary>
public sealed record MarcaEmpresaResponseDto(
    string? ColorMarca,
    LogoEmpresaResponseDto? LogoClaro,
    LogoEmpresaResponseDto? LogoOscuro);

/// <summary>Logo activo de un tipo, con una URL prefirmada de corta duración (RN-91).</summary>
public sealed record LogoEmpresaResponseDto(
    Guid ArchivoId,
    string Url,
    string NombreOriginal,
    long TamanoBytes);
