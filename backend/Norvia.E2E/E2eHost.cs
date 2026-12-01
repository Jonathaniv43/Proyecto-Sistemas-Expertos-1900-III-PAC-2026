using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Norvia.E2E;

public static class E2eHost
{
  /// <summary>
  /// Calienta la base (migraciones ya aplicadas en CI) ejecutando los seeders una vez y sale.
  /// El arranque largo de la API en Playwright reutiliza datos ya sembrados.
  /// </summary>
  public const string PrepareFlag = "--prepare";

  public static async Task<int> Main(string[] args)
    {
        if (args.Any(a => string.Equals(a, PrepareFlag, StringComparison.OrdinalIgnoreCase)))
        {
            await PrepareAsync();
            return 0;
        }

        await RunAsync();
        return 0;
    }

    public static Task PrepareAsync()
    {
        Console.WriteLine("Norvia E2E: preparando base (seeders)...");
        using var factory = new E2eWebApplicationFactory();
        using var _ = factory.CreateClient();
        Console.WriteLine("Norvia E2E: base lista.");
        return Task.CompletedTask;
    }

    public static async Task RunAsync()
    {
        var rutaCorreos = E2eStackSettings.CorreosJsonlPath;
        if (File.Exists(rutaCorreos))
            File.WriteAllText(rutaCorreos, string.Empty);

        Console.WriteLine($"Norvia E2E: API en {E2eStackSettings.ApiBaseUrl}");
        Console.WriteLine($"Captura de correos: {rutaCorreos}");

        using var factory = new E2eWebApplicationFactory();
        _ = factory.CreateClient();
        var host = factory.Services.GetRequiredService<IHost>();
        await host.WaitForShutdownAsync();
    }
}