namespace Norvia.Application.Features.Auth.DTOs;

/// <summary>
/// Resultado interno de abrir o renovar sesión: el JSON público y el refresh en claro para Set-Cookie.
/// No se serializa tal cual a HTTP.
/// </summary>
public sealed record SesionEmitidaDto(SesionResponseDto Cuerpo, string RefreshPlano);
