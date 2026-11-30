namespace Norvia.Application.Common.Almacenamiento;

/// <summary>Sección <c>Almacenamiento</c> (variables <c>Almacenamiento__*</c> del .env).</summary>
public sealed class AlmacenamientoOpciones
{
    public const string Seccion = "Almacenamiento";

    public string Endpoint { get; set; } = string.Empty;
    /// <summary>Endpoint opcional para firmar URLs de descarga alcanzables desde el navegador (p. ej. <c>http://localhost:9000</c> en Docker).</summary>
    public string? EndpointPublico { get; set; }
    public string AccessKeyId { get; set; } = string.Empty;
    public string SecretAccessKey { get; set; } = string.Empty;
    public string Region { get; set; } = "us-east-1";
    public string Bucket { get; set; } = string.Empty;
    public int MinutosUrlDescarga { get; set; } = 5;
}
