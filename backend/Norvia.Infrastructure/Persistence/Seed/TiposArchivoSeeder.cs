using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Norvia.Domain.Entities.Catalogos;
using Norvia.Infrastructure.Data;

namespace Norvia.Infrastructure.Persistence.Seed;

/// <summary>Sincroniza la tabla <see cref="TipoArchivoCatalogo"/> con <see cref="CatalogoTiposArchivo"/>.</summary>
public sealed class TiposArchivoSeeder(NorviaDbContext db, ILogger<TiposArchivoSeeder> log)
{
    public async Task EjecutarAsync(CancellationToken ct)
    {
        if (!await db.Database.CanConnectAsync(ct))
            return;

        try
        {
            await SincronizarAsync(ct);
        }
        catch (Exception ex)
        {
            log.LogWarning(ex, "TiposArchivoSeeder omitido (¿falta migración?).");
        }
    }

    private async Task SincronizarAsync(CancellationToken ct)
    {
        var enBd = await db.TipoArchivo.IgnoreQueryFilters().ToDictionaryAsync(t => t.Codigo, ct);

        foreach (var (codigo, nombre, recurso, tipos, tamano, maximo) in CatalogoTiposArchivo.Filas)
        {
            if (enBd.TryGetValue(codigo, out var fila))
            {
                fila.Nombre = nombre;
                fila.Recurso = recurso;
                fila.TiposContenido = tipos;
                fila.TamanoMaximoMb = tamano;
                fila.MaximoPorRecurso = maximo;
                fila.Activo = true;
            }
            else
            {
                db.TipoArchivo.Add(new TipoArchivoCatalogo
                {
                    Id = Guid.CreateVersion7(),
                    Codigo = codigo,
                    Nombre = nombre,
                    Recurso = recurso,
                    TiposContenido = tipos,
                    TamanoMaximoMb = tamano,
                    MaximoPorRecurso = maximo,
                    Activo = true,
                });
            }
        }

        await db.SaveChangesAsync(ct);
    }
}
