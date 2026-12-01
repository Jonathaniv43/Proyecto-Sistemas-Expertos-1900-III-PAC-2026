using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Norvia.E2E;

public static class E2eHost
{
  /// <summary>Semilla la BD y sale (paso aparte en CI antes del host en background).</summary>
  public const string PrepareFlag = "--prepare";

  /// <summary>Tras <see cref="PrepareFlag"/>, no vuelve a ejecutar <c>InicializarBaseDatosAsync</c> antes de Kestrel.</summary>
  public const string SinSemillaFlag = "--sin-semilla";

  /// <summary>Tras sembrar en el mismo proceso, deja la API escuchando (CI: <c>--prepare --serve</c>).</summary>
  public const string ServeFlag = "--serve";

  public static async Task<int> Main(string[] args)
    {
        var prepare = args.Any(a => string.Equals(a, PrepareFlag, StringComparison.OrdinalIgnoreCase));
        var serve = args.Any(a => string.Equals(a, ServeFlag, StringComparison.OrdinalIgnoreCase));

        if (prepare)
            await PrepareAsync();

        if (serve)
        {
            await RunAsync(omitirInicializacionDb: true);
            return 0;
        }

        if (prepare)
            return 0;

        var omitirSeed = args.Any(a => string.Equals(a, SinSemillaFlag, StringComparison.OrdinalIgnoreCase))
            || E2eStackSettings.OmitirInicializacionAlIniciar;
        await RunAsync(omitirSeed);
        return 0;
    }

    public static Task PrepareAsync()
    {
        Console.WriteLine("Norvia E2E: preparando base (seeders)...");
        using var factory = new E2eWebApplicationFactory(omitirInicializacionDb: false);
        using var _ = factory.CreateClient();
        Console.WriteLine("Norvia E2E: base lista.");
        return Task.CompletedTask;
    }

    public static async Task RunAsync(bool omitirInicializacionDb = false)
    {
        var rutaCorreos = E2eStackSettings.CorreosJsonlPath;
        if (File.Exists(rutaCorreos))
            File.WriteAllText(rutaCorreos, string.Empty);

        Console.WriteLine($"Norvia E2E: API en {E2eStackSettings.ApiBaseUrl}");
        Console.WriteLine($"Captura de correos: {rutaCorreos}");
        if (omitirInicializacionDb)
            Console.WriteLine("Norvia E2E: semilla ya aplicada; Kestrel sin re-ejecutar seeders.");

        using var factory = new E2eWebApplicationFactory(omitirInicializacionDb);
        _ = factory.CreateClient();
        var host = factory.Services.GetRequiredService<IHost>();
        await host.WaitForShutdownAsync();
    }
}