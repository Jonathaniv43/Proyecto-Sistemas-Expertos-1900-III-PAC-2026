using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Norvia.Application.Common.Almacenamiento;
using Norvia.Application.Common.Correo;

namespace Norvia.E2E;

internal sealed class E2eWebApplicationFactory : WebApplicationFactory<global::Program>
{
    private readonly bool _omitirInicializacionDb;

    public E2eWebApplicationFactory(bool omitirInicializacionDb = false) =>
        _omitirInicializacionDb = omitirInicializacionDb;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        var configuracion = E2eStackSettings.ConfiguracionParaHost(_omitirInicializacionDb);
        foreach (var (clave, valor) in configuracion)
            builder.UseSetting(clave, valor);

        // UseSetting a veces no llega a WebApplication.CreateBuilder; esto sí.
        builder.ConfigureAppConfiguration((_, config) =>
            config.AddInMemoryCollection(
                configuracion.ToDictionary(static kv => kv.Key, static kv => kv.Value)));

        builder.UseKestrel();
        builder.UseUrls(E2eStackSettings.ApiBaseUrl);

        builder.ConfigureTestServices(servicios =>
        {
            servicios.AddSingleton<IEnvioCorreo, CorreoJsonlCaptura>();
            servicios.AddSingleton<IAlmacenamientoArchivos, AlmacenamientoFalso>();
        });
    }
}