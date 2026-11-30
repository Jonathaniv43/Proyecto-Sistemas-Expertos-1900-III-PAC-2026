using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Norvia.Infrastructure.Data;

namespace Norvia.Infrastructure.Persistence.Seed;

public static class InicializacionBaseDatos
{
    /// <summary>Ejecuta migraciones opcionales (si <c>BaseDatos:MigrarAlIniciar</c> es true) y los seeders al arrancar. Se llama desde Program.cs.</summary>
    public static async Task InicializarBaseDatosAsync(this IServiceProvider servicios, CancellationToken cancellationToken = default)
    {
        using var scope = servicios.CreateScope();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        if (configuration.GetValue<bool>("BaseDatos:MigrarAlIniciar"))
        {
            var db = scope.ServiceProvider.GetRequiredService<NorviaDbContext>();
            await db.Database.MigrateAsync(cancellationToken);
        }
        await scope.ServiceProvider.GetRequiredService<PermisosSeeder>().EjecutarAsync(cancellationToken);
        await scope.ServiceProvider.GetRequiredService<PlantillasCorreoSeeder>().EjecutarAsync(cancellationToken);
        await scope.ServiceProvider.GetRequiredService<TiposDocumentoIdentidadSeeder>().EjecutarAsync(cancellationToken);
        await scope.ServiceProvider.GetRequiredService<TiposRespuestaPreguntaSeeder>().EjecutarAsync(cancellationToken);
        await scope.ServiceProvider.GetRequiredService<TiposArchivoSeeder>().EjecutarAsync(cancellationToken);
        // HU-097: contenido SST inicial; necesita los tipos de respuesta.
        await scope.ServiceProvider.GetRequiredService<CatalogoSstSeeder>().EjecutarAsync(cancellationToken);
        await scope.ServiceProvider.GetRequiredService<StaffSeeder>().EjecutarAsync(cancellationToken);
    }
}
