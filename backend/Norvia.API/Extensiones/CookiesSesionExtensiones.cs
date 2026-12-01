using Microsoft.Extensions.Options;
using Norvia.Infrastructure.Opciones;

namespace Norvia.API.Extensiones;

/// <summary>Escribe y borra la cookie HttpOnly del refresh (solo capa API).</summary>
public static class CookiesSesionExtensiones
{
    public static void EstablecerRefresh(
        this HttpResponse response,
        string refreshPlano,
        CookiesOpciones cookies,
        JwtOpciones jwt)
    {
        response.Cookies.Append(cookies.RefreshName, refreshPlano, Opciones(cookies, jwt.RefreshDias));
    }

    public static void BorrarRefresh(this HttpResponse response, CookiesOpciones cookies)
    {
        // Path/Domain/Secure/SameSite deben coincidir con Set-Cookie o el navegador no la quita.
        response.Cookies.Delete(cookies.RefreshName, Opciones(cookies, maxAgeDias: null));
    }

    public static string? LeerRefresh(this HttpRequest request, CookiesOpciones cookies) =>
        request.Cookies.TryGetValue(cookies.RefreshName, out var valor) ? valor : null;

    private static CookieOptions Opciones(CookiesOpciones cookies, int? maxAgeDias) => new()
    {
        HttpOnly = true,
        Secure = cookies.Secure,
        SameSite = ModoSameSite(cookies),
        Domain = cookies.Domain,
        Path = string.IsNullOrWhiteSpace(cookies.Path) ? "/" : cookies.Path,
        MaxAge = maxAgeDias is int dias ? TimeSpan.FromDays(dias) : null,
    };

    private static SameSiteMode ModoSameSite(CookiesOpciones cookies) =>
        cookies.SameSite.Trim().ToLowerInvariant() switch
        {
            "none" => SameSiteMode.None,
            "strict" => SameSiteMode.Strict,
            _ => SameSiteMode.Lax,
        };
}
