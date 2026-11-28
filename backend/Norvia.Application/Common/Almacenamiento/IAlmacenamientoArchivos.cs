namespace Norvia.Application.Common.Almacenamiento;

public interface IAlmacenamientoArchivos
{
    /// <summary>Sube <paramref name="contenido"/> bajo <paramref name="clave"/> y devuelve su tamaño y hash SHA-256.</summary>
    Task<ObjetoSubido> SubirAsync(string clave, Stream contenido, string tipoContenido, CancellationToken ct = default);

    /// <summary>
    /// URL prefirmada GET, válida por <c>MinutosUrlDescarga</c> minutos.
    /// Imágenes y PDF: Content-Disposition inline (se ven en el navegador, como al abrir el objeto en S3).
    /// El resto: attachment (descarga con el nombre original).
    /// </summary>
    Task<string> GenerarUrlDescargaAsync(string clave, string nombreDescarga, string tipoContenido, CancellationToken ct = default);

    Task<bool> ExisteAsync(string clave, CancellationToken ct = default);
}

public sealed record ObjetoSubido(long TamañoBytes, string HashSha256);
