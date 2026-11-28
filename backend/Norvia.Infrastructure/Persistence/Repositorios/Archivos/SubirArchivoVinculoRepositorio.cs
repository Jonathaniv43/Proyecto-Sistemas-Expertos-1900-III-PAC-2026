using Microsoft.EntityFrameworkCore;
using Norvia.Application.Features.Archivos.SubirArchivoVinculo;
using Norvia.Domain.Entities.Acceso;
using Norvia.Domain.Entities.Archivos;
using Norvia.Infrastructure.Data;

namespace Norvia.Infrastructure.Persistence.Repositorios.Archivos;

public sealed class SubirArchivoVinculoRepositorio(NorviaDbContext db) : ISubirArchivoVinculoRepositorio
{
    public Task<VinculoEmpresa?> BuscarVinculoAsync(Guid vinculoEmpresaId, CancellationToken ct) =>
        db.VinculoEmpresa.FirstOrDefaultAsync(v => v.Id == vinculoEmpresaId, ct);

    public Task<short> RolDelVinculoAsync(Guid vinculoId, CancellationToken ct) =>
        db.VinculoEmpresa.AsNoTracking()
            .Where(v => v.Id == vinculoId)
            .Select(v => v.RolId)
            .SingleAsync(ct);

    public async Task DesactivarArchivosAnterioresAsync(Guid vinculoEmpresaId, Guid tipoArchivoId, CancellationToken ct)
    {
        var archivoIds = await db.ArchivoVinculo
            .Where(av => av.VinculoEmpresaId == vinculoEmpresaId)
            .Select(av => av.ArchivoId)
            .ToListAsync(ct);

        await db.Archivo
            .Where(a => archivoIds.Contains(a.Id) && a.TipoArchivoId == tipoArchivoId && a.Activo)
            .ExecuteUpdateAsync(s => s.SetProperty(a => a.Activo, false), ct);
    }

    public Task AgregarAsync(Archivo archivo, ArchivoVinculo archivoVinculo, CancellationToken ct)
    {
        db.Archivo.Add(archivo);
        db.ArchivoVinculo.Add(archivoVinculo);
        return Task.CompletedTask;
    }
}
