using Microsoft.EntityFrameworkCore;
using Norvia.Application.Features.Archivos.SubirArchivoEvento;
using Norvia.Domain.Entities.Accidentes;
using Norvia.Domain.Entities.Archivos;
using Norvia.Infrastructure.Data;

namespace Norvia.Infrastructure.Persistence.Repositorios.Archivos;

public sealed class SubirArchivoEventoRepositorio(NorviaDbContext db) : ISubirArchivoEventoRepositorio
{
    public Task<Accidente?> BuscarAccidenteAsync(Guid accidenteId, CancellationToken ct) =>
        db.Accidente.FirstOrDefaultAsync(a => a.Id == accidenteId, ct);

    public async Task DesactivarArchivosAnterioresAsync(Guid accidenteId, Guid tipoArchivoId, CancellationToken ct)
    {
        var archivoIds = await db.ArchivoAccidente
            .Where(aa => aa.AccidenteId == accidenteId)
            .Select(aa => aa.ArchivoId)
            .ToListAsync(ct);

        await db.Archivo
            .Where(a => archivoIds.Contains(a.Id) && a.TipoArchivoId == tipoArchivoId && a.Activo)
            .ExecuteUpdateAsync(s => s.SetProperty(a => a.Activo, false), ct);
    }

    public Task AgregarAsync(Archivo archivo, ArchivoAccidente archivoAccidente, CancellationToken ct)
    {
        db.Archivo.Add(archivo);
        db.ArchivoAccidente.Add(archivoAccidente);
        return Task.CompletedTask;
    }
}
