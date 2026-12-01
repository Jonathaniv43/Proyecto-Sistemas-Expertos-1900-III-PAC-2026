using System.Security.Cryptography;
using Amazon.S3;
using Amazon.S3.Model;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using Microsoft.Extensions.Options;
using Norvia.Application.Common.Almacenamiento;
using Norvia.Infrastructure.Almacenamiento;

namespace Norvia.Tests.Almacenamiento;

/// <summary>
/// Prueba S3AlmacenamientoArchivos contra LocalStack (S3-compatible) levantado por Testcontainers.
/// Cubre subir, verificar existencia, generar URL prefirmada y descargarla con HttpClient.
/// </summary>
public sealed class AlmacenamientoFixture : IAsyncLifetime
{
    private const string AccessKey = "test";
    private const string SecretKey = "test";
    public const string Bucket = "norvia-pruebas";

    // adobe/s3mock: mock S3 sin licencia; puerto 9090 HTTP; acepta cualquier credencial.
    private readonly IContainer _s3mock = new ContainerBuilder("adobe/s3mock:latest")
        .WithPortBinding(9090, true)
        .WithEnvironment("initialBuckets", Bucket)
        .WithWaitStrategy(Wait.ForUnixContainer()
            .UntilHttpRequestIsSucceeded(r => r.ForPort(9090)))
        .Build();

    public S3AlmacenamientoArchivos Servicio { get; private set; } = null!;
    public string Endpoint { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        await _s3mock.StartAsync();

        Endpoint = $"http://{_s3mock.Hostname}:{_s3mock.GetMappedPublicPort(9090)}";
        var opciones = new AlmacenamientoOpciones
        {
            Endpoint = Endpoint,
            AccessKeyId = AccessKey,
            SecretAccessKey = SecretKey,
            Region = "us-east-1",
            Bucket = Bucket,
            MinutosUrlDescarga = 5,
        };
        Servicio = new S3AlmacenamientoArchivos(Options.Create(opciones));

        using var adminClient = new AmazonS3Client(
            AccessKey,
            SecretKey,
            new AmazonS3Config { ServiceURL = Endpoint, ForcePathStyle = true, AuthenticationRegion = "us-east-1" });
        await adminClient.PutBucketAsync(new PutBucketRequest { BucketName = Bucket, UseClientRegion = true });
    }

    public async Task DisposeAsync()
    {
        Servicio.Dispose();
        await _s3mock.DisposeAsync();
    }
}

[CollectionDefinition("almacenamiento")]
public sealed class ColeccionAlmacenamiento : ICollectionFixture<AlmacenamientoFixture> { }

[Collection("almacenamiento")]
public sealed class AlmacenamientoTests(AlmacenamientoFixture fixture)
{
    [Fact]
    public async Task Subir_devuelve_tamaño_y_hash_correctos()
    {
        var contenido = "Hola Norvia SST"u8.ToArray();
        var hashEsperado = Convert.ToHexString(SHA256.HashData(contenido)).ToLowerInvariant();

        var resultado = await fixture.Servicio.SubirAsync(
            "pruebas/hola.txt",
            new MemoryStream(contenido),
            "text/plain");

        Assert.Equal(contenido.Length, resultado.TamañoBytes);
        Assert.Equal(hashEsperado, resultado.HashSha256);
    }

    [Fact]
    public async Task Existe_devuelve_true_tras_subir_y_false_si_no_existe()
    {
        await fixture.Servicio.SubirAsync(
            "pruebas/existe.txt",
            new MemoryStream("x"u8.ToArray()),
            "text/plain");

        Assert.True(await fixture.Servicio.ExisteAsync("pruebas/existe.txt"));
        Assert.False(await fixture.Servicio.ExisteAsync("pruebas/no-existe-nunca.txt"));
    }

    [Fact]
    public async Task Url_prefirmada_descarga_el_contenido_original()
    {
        var contenido = "Contenido del archivo de prueba"u8.ToArray();
        await fixture.Servicio.SubirAsync(
            "pruebas/descarga.bin",
            new MemoryStream(contenido),
            "application/octet-stream");

        var url = await fixture.Servicio.GenerarUrlDescargaAsync("pruebas/descarga.bin", "descarga.bin", "application/octet-stream");

        using var http = new HttpClient();
        var respuesta = await http.GetAsync(url);
        respuesta.EnsureSuccessStatusCode();

        var descargado = await respuesta.Content.ReadAsByteArrayAsync();
        Assert.Equal(contenido, descargado);
    }

    [Fact]
    public async Task Url_prefirmada_incluye_content_disposition_con_nombre_de_descarga()
    {
        await fixture.Servicio.SubirAsync(
            "pruebas/cd.txt",
            new MemoryStream("cd"u8.ToArray()),
            "text/plain");

        var url = await fixture.Servicio.GenerarUrlDescargaAsync("pruebas/cd.txt", "mi-archivo.txt", "text/plain");

        // La URL firmada lleva response-content-disposition como query param.
        Assert.Contains("response-content-disposition", url, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("mi-archivo.txt", url, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("attachment", url, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Url_prefirmada_de_imagen_es_inline_sin_filename()
    {
        await fixture.Servicio.SubirAsync(
            "pruebas/foto.jpg",
            new MemoryStream([0xFF, 0xD8, 0xFF, 0xD9]),
            "image/jpeg");

        var url = await fixture.Servicio.GenerarUrlDescargaAsync("pruebas/foto.jpg", "bodega.jpg", "image/jpeg");

        Assert.Contains("inline", url, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("attachment", url, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("filename", url, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("image%2Fjpeg", url, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Url_prefirmada_usa_endpoint_publico_cuando_esta_configurado()
    {
        var opciones = new AlmacenamientoOpciones
        {
            Endpoint = "http://minio:9000",
            EndpointPublico = "http://localhost:9000",
            AccessKeyId = "test",
            SecretAccessKey = "test",
            Region = "us-east-1",
            Bucket = AlmacenamientoFixture.Bucket,
            MinutosUrlDescarga = 5,
        };
        using var servicio = new S3AlmacenamientoArchivos(Options.Create(opciones));

        var url = await servicio.GenerarUrlDescargaAsync("pruebas/publico.pdf", "publico.pdf", "application/pdf");

        Assert.StartsWith("http://localhost:9000/", url, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("minio:9000", url, StringComparison.OrdinalIgnoreCase);
    }
}
