namespace Norvia.E2E;

/// <summary>
/// Valores fijos de la pila Playwright. Solo usa <see cref="Norvia.E2E"/>; no van en Correo ni en .env de la API.
/// </summary>
internal static class E2eStackSettings
{
    public const string ApiBaseUrl = "http://127.0.0.1:5167";
    public const string CorreosJsonlFileName = "correos.jsonl";

    /// <summary><c>frontend/e2e/correos.jsonl</c> (gitignored). Se busca subiendo desde el binario.</summary>
    public static string CorreosJsonlPath
    {
        get
        {
            for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
            {
                var e2e = Path.Combine(dir.FullName, "frontend", "e2e");
                if (Directory.Exists(e2e))
                    return Path.Combine(e2e, CorreosJsonlFileName);
            }

            throw new InvalidOperationException(
                "No se encontró frontend/e2e (correos.jsonl). Ejecutá Norvia.E2E desde el repo.");
        }
    }

    /// <summary>En CI es 5432; en local podés usar <c>E2E_POSTGRES_CONNECTION</c> (p. ej. puerto 5434).</summary>
    public static string Postgres =>
        string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("E2E_POSTGRES_CONNECTION"))
            ? "Host=localhost;Port=5432;Database=norvia_e2e;Username=norvia;Password=norvia_e2e"
            : Environment.GetEnvironmentVariable("E2E_POSTGRES_CONNECTION")!.Trim();

    /// <summary>
    /// Tras <c>--prepare</c> en CI (<c>NORVIA_E2E_SEMBRADO=1</c>), el host largo no vuelve a ejecutar seeders
    /// antes de abrir Kestrel (Program.cs).
    /// </summary>
    public static bool OmitirInicializacionAlIniciar =>
        string.Equals(Environment.GetEnvironmentVariable("NORVIA_E2E_SEMBRADO"), "1", StringComparison.Ordinal);

    public static IReadOnlyDictionary<string, string?> ConfiguracionParaHost(bool omitirInicializacionDb)
    {
        var config = new Dictionary<string, string?>(ConfiguracionBase);
        if (omitirInicializacionDb)
            config["BaseDatos:OmitirInicializacionAlIniciar"] = "true";
        return config;
    }

    private static IReadOnlyDictionary<string, string?> ConfiguracionBase => new Dictionary<string, string?>
    {
        ["ConnectionStrings:PostgresConnection"] = Postgres,
        ["Jwt:Key"] = "e2e-jwt-key-norvia-minimo-32-caracteres!!",
        ["Jwt:Issuer"] = "norvia-e2e",
        ["Jwt:Audience"] = "norvia-e2e",
        ["Jwt:AccessMinutos"] = "15",
        ["Jwt:RefreshDias"] = "1",
        ["EmpresaId:Key"] = "e2e-empresa-id-key-32chars-min!!",
        ["Cors:Origenes"] = "http://localhost:4173,http://127.0.0.1:4173",
        ["Cookies:RefreshName"] = "norvia_refresh",
        ["Cookies:AccessName"] = "norvia_access",
        ["Cookies:Domain"] = "127.0.0.1",
        ["Cookies:Path"] = "/",
        ["Cookies:SameSite"] = "Lax",
        ["Cookies:Secure"] = "false",
        ["Cookies:HttpOnly"] = "true",
        ["StaffSeed:Email"] = "staff@pruebas.norvia",
        ["StaffSeed:Password"] = "Staff#Pruebas2026",
        ["CatalogoSst:Cargar"] = "true",
        ["Notificaciones:Habilitado"] = "false",
        ["Correo:UrlBaseFrontend"] = "http://localhost:4173",
        ["Correo:ApiKeyResend"] = "e2e-no-usado",
        ["Correo:Remitente"] = "noreply@e2e.norvia",
        ["Correo:RemitenteNombre"] = "Norvia E2E",
        ["Almacenamiento:Endpoint"] = "http://localhost:9090",
        ["Almacenamiento:AccessKeyId"] = "test",
        ["Almacenamiento:SecretAccessKey"] = "test",
        ["Almacenamiento:Region"] = "us-east-1",
        ["Almacenamiento:Bucket"] = "norvia-e2e",
        ["Almacenamiento:MinutosUrlDescarga"] = "5",
        ["Microsoft:ClientId"] = "e2e-placeholder",
        ["Microsoft:ClientSecret"] = "e2e-placeholder",
        ["Microsoft:Tenant"] = "common",
        ["Microsoft:RedirectUris"] = "http://localhost:4173/auth/microsoft/callback",
    };

    public static IReadOnlyDictionary<string, string?> Configuracion => ConfiguracionParaHost(OmitirInicializacionAlIniciar);
}