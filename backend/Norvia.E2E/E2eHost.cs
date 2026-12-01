using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Norvia.E2E;

public static class E2eHost
{
    public static async Task<int> Main(string[] args)
    {
        await RunAsync();
        return 0;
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
        using var scope = factory.Services.CreateScope();
        var host = scope.ServiceProvider.GetRequiredService<IHost>();
        await host.StartAsync();
        await host.WaitForShutdownAsync();
    }
}