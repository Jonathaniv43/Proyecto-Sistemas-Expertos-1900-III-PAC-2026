using Microsoft.EntityFrameworkCore;
using Norvia.Application.Features.Archivos.SubirArchivoTarea;
using Norvia.Domain.Entities.Archivos;
using Norvia.Domain.Entities.Plan;
using Norvia.Infrastructure.Data;

namespace Norvia.Infrastructure.Persistence.Repositorios.Archivos;

public sealed class SubirArchivoTareaRepositorio(NorviaDbContext db) : ISubirArchivoTareaRepositorio
{
    public Task<Tarea?> BuscarTareaAsync(Guid tareaId, CancellationToken ct) =>
        db.Tarea.FirstOrDefaultAsync(t => t.Id == tareaId, ct);

    public Task<short> RolDelVinculoAsync(Guid vinculoId, CancellationToken ct) =>
        db.VinculoEmpresa.AsNoTracking()
            .Where(v => v.Id == vinculoId)
            .Select(v => v.RolId)
            .SingleAsync(ct);

    public async Task DesactivarArchivosAnterioresAsync(Guid tareaId, Guid tipoArchivoId, CancellationToken ct)
    {
        var archivoIds = await db.ArchivoTarea
            .Where(at => at.TareaId == tareaId)
            .Select(at => at.ArchivoId)
            .ToListAsync(ct);

        await db.Archivo
            .Where(a => archivoIds.Contains(a.Id) && a.TipoArchivoId == tipoArchivoId && a.Activo)
            .ExecuteUpdateAsync(s => s.SetProperty(a => a.Activo, false), ct);
    }

    public Task AgregarAsync(Archivo archivo, ArchivoTarea archivoTarea, CancellationToken ct)
    {
        db.Archivo.Add(archivo);
        db.ArchivoTarea.Add(archivoTarea);
        return Task.CompletedTask;
    }
}
