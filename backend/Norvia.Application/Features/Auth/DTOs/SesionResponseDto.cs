namespace Norvia.Application.Features.Auth.DTOs;

/// <summary>Cuerpo JSON de login y refresh: access JWT y su vida en segundos. El refresh va en cookie HttpOnly.</summary>
public sealed record SesionResponseDto(string AccessToken, int ExpiresIn);
