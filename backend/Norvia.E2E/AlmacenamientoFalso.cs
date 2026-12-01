using System.Collections.Concurrent;
using System.Security.Cryptography;
using Norvia.Application.Common.Almacenamiento;

namespace Norvia.E2E;

internal sealed class AlmacenamientoFalso : IAlmacenamientoArchivos
{
    private readonly ConcurrentDictionary<string, byte[]> _objetos = new();

    public Task<ObjetoSubido> SubirAsync(string clave, Stream contenido, string tipoContenido, CancellationToken ct)
    {
        using var ms = new MemoryStream();
        contenido.CopyTo(ms);
        var bytes = ms.ToArray();
        _objetos[clave] = bytes;
        var hash = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        return Task.FromResult(new ObjetoSubido(bytes.LongLength, hash));
    }

    public Task<string> GenerarUrlDescargaAsync(string clave, string nombreDescarga, string tipoContenido, CancellationToken ct) =>
        Task.FromResult($"https://almacenamiento-falso.e2e/{Uri.EscapeDataString(clave)}");

    public Task<bool> ExisteAsync(string clave, CancellationToken ct) =>
        Task.FromResult(_objetos.ContainsKey(clave));
}