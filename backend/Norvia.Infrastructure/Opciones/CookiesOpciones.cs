namespace Norvia.Infrastructure.Opciones;

/// <summary>Sección <c>Cookies</c> (variables <c>Cookies__*</c> del .env). Cookie HttpOnly del refresh.</summary>
public sealed class CookiesOpciones
{
    public const string Seccion = "Cookies";

    public string RefreshName { get; set; } = string.Empty;
    /// <summary>Reservado: el access JWT sigue en memoria y en Authorization Bearer.</summary>
    public string AccessName { get; set; } = string.Empty;
    /// <summary>Solo hostname (sin esquema). Ej.: <c>localhost</c> o <c>norvia-0287.onrender.com</c>.</summary>
    public string Domain { get; set; } = string.Empty;
    public string Path { get; set; } = "/";
    /// <summary><c>none</c> o <c>lax</c> (también acepta Strict).</summary>
    public string SameSite { get; set; } = "lax";
    public bool Secure { get; set; }
    public bool HttpOnly { get; set; } = true;

    public bool EsNone() =>
        string.Equals(SameSite.Trim(), "none", StringComparison.OrdinalIgnoreCase);

    public bool EsValida()
    {
        if (string.IsNullOrWhiteSpace(RefreshName) || string.IsNullOrWhiteSpace(Domain))
            return false;
        if (Domain.Contains("://", StringComparison.Ordinal))
            return false;
        return !EsNone() || Secure;
    }
}
