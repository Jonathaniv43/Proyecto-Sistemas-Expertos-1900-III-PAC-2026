using System.Security.Cryptography;
using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Options;
using Norvia.Application.Common.Almacenamiento;

namespace Norvia.Infrastructure.Almacenamiento;

public sealed class S3AlmacenamientoArchivos : IAlmacenamientoArchivos, IDisposable
{
    private readonly AmazonS3Client _client;
    private readonly AmazonS3Client? _clientPublico;
    private readonly AlmacenamientoOpciones _opciones;

    public S3AlmacenamientoArchivos(IOptions<AlmacenamientoOpciones> opciones)
    {
        _opciones = opciones.Value;
        _client = CrearCliente(_opciones.Endpoint);

        // En Docker la API alcanza S3 por red interna (p. ej. http://minio:9000), pero el navegador
        // descarga desde http://localhost:9000; firmar con el endpoint público mantiene válida SigV4.
        if (!string.IsNullOrWhiteSpace(_opciones.EndpointPublico)
            && !string.Equals(_opciones.EndpointPublico.TrimEnd('/'), _opciones.Endpoint.TrimEnd('/'), StringComparison.OrdinalIgnoreCase))
        {
            _clientPublico = CrearCliente(_opciones.EndpointPublico);
        }
    }

    private AmazonS3Client CrearCliente(string serviceUrl) => new(
        _opciones.AccessKeyId,
        _opciones.SecretAccessKey,
        new AmazonS3Config
        {
            ServiceURL = serviceUrl,
            ForcePathStyle = true,
            AuthenticationRegion = _opciones.Region,
        });

    public async Task<ObjetoSubido> SubirAsync(string clave, Stream contenido, string tipoContenido, CancellationToken ct = default)
    {
        // Buffereamos para calcular hash + tamaño en un solo pase sin consumir el stream dos veces.
        using var buffer = new MemoryStream();
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var temp = new byte[81_920];
        int leido;
        while ((leido = await contenido.ReadAsync(temp, ct)) > 0)
        {
            await buffer.WriteAsync(temp.AsMemory(0, leido), ct);
            hash.AppendData(temp, 0, leido);
        }

        var hashHex = Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant();
        var tamañoBytes = buffer.Length;

        buffer.Position = 0;
        await _client.PutObjectAsync(new PutObjectRequest
        {
            BucketName = _opciones.Bucket,
            Key = clave,
            InputStream = buffer,
            ContentType = tipoContenido,
        }, ct);

        return new ObjetoSubido(tamañoBytes, hashHex);
    }

    public Task<string> GenerarUrlDescargaAsync(string clave, string nombreDescarga, string tipoContenido, CancellationToken ct = default)
    {
        var endpointDescarga = _clientPublico is not null ? _opciones.EndpointPublico! : _opciones.Endpoint;
        var clienteDescarga = _clientPublico ?? _client;
        // GetPreSignedURL es síncrono (solo criptografía, sin red); lo envolvemos en Task.FromResult.
        // Usamos HTTP cuando el endpoint es HTTP (MinIO/LocalStack local); HTTPS para Neon/S3 real.
        var protocolo = endpointDescarga.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
            ? Protocol.HTTP
            : Protocol.HTTPS;
        var verEnNavegador = tipoContenido.StartsWith("image/", StringComparison.OrdinalIgnoreCase)
            || string.Equals(tipoContenido, "application/pdf", StringComparison.OrdinalIgnoreCase);
        var nombre = nombreDescarga.Replace("\"", string.Empty, StringComparison.Ordinal);
        var url = clienteDescarga.GetPreSignedURL(new GetPreSignedUrlRequest
        {
            BucketName = _opciones.Bucket,
            Key = clave,
            Verb = HttpVerb.GET,
            Expires = DateTime.UtcNow.AddMinutes(_opciones.MinutosUrlDescarga),
            Protocol = protocolo,
            ResponseHeaderOverrides = new ResponseHeaderOverrides
            {
                ContentType = tipoContenido,
                // Sin filename: si va en la disposición, el navegador descarga en vez de mostrar.
                ContentDisposition = verEnNavegador
                    ? "inline"
                    : $"attachment; filename=\"{nombre}\"",
            },
        });
        return Task.FromResult(url);
    }

    public async Task<bool> ExisteAsync(string clave, CancellationToken ct = default)
    {
        try
        {
            await _client.GetObjectMetadataAsync(_opciones.Bucket, clave, ct);
            return true;
        }
        catch (AmazonS3Exception ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return false;
        }
    }

    public void Dispose()
    {
        _clientPublico?.Dispose();
        _client.Dispose();
    }
}
