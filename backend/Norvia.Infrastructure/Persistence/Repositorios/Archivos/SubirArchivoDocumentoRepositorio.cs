using Microsoft.EntityFrameworkCore;
using Norvia.Application.Features.Archivos.SubirArchivoDocumento;
using Norvia.Domain.Entities.Archivos;
using Norvia.Domain.Entities.Documentos;
using Norvia.Infrastructure.Data;

namespace Norvia.Infrastructure.Persistence.Repositorios.Archivos;

public sealed class SubirArchivoDocumentoRepositorio(NorviaDbContext db) : ISubirArchivoDocumentoRepositorio
{
    public Task<Documento?> BuscarDocumentoAsync(Guid documentoId, CancellationToken ct) =>
        db.Documento.FirstOrDefaultAsync(d => d.Id == documentoId, ct);

    public async Task DesactivarArchivosAnterioresAsync(Guid documentoId, Guid tipoArchivoId, CancellationToken ct)
    {
        var archivoIds = await db.ArchivoDocumento
            .Where(ad => ad.DocumentoId == documentoId)
            .Select(ad => ad.ArchivoId)
            .ToListAsync(ct);

        await db.Archivo
            .Where(a => archivoIds.Contains(a.Id) && a.TipoArchivoId == tipoArchivoId && a.Activo)
            .ExecuteUpdateAsync(s => s.SetProperty(a => a.Activo, false), ct);
    }

    public Task AgregarAsync(Archivo archivo, ArchivoDocumento archivoDocumento, CancellationToken ct)
    {
        db.Archivo.Add(archivo);
        db.ArchivoDocumento.Add(archivoDocumento);
        return Task.CompletedTask;
    }
}
