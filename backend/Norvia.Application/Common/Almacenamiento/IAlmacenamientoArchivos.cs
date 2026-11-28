namespace Norvia.Application.Common.Almacenamiento;

public interface IAlmacenamientoArchivos
{
    /// <summary>Sube <paramref name="contenido"/> bajo <paramref name="clave"/> y devuelve su tamaño y hash SHA-256.</summary>
    Task<ObjetoSubido> SubirAsync(string clave, Stream contenido, string tipoContenido, CancellationToken ct = default);

    /// <summary>URL prefirmada GET con Content-Disposition attachment, válida por <c>MinutosUrlDescarga</c> minutos.</summary>
    Task<string> GenerarUrlDescargaAsync(string clave, string nombreDescarga, CancellationToken ct = default);

    Task<bool> ExisteAsync(string clave, CancellationToken ct = default);
}

public sealed record ObjetoSubido(long TamañoBytes, string HashSha256);
