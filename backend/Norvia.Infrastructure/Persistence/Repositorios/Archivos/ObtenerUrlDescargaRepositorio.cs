using Microsoft.EntityFrameworkCore;
using Norvia.Application.Features.Archivos.Common;
using Norvia.Application.Features.Archivos.ObtenerUrlDescarga;
using Norvia.Domain.Entities.Archivos;
using Norvia.Domain.Entities.Catalogos;
using Norvia.Domain.Enums;
using Norvia.Infrastructure.Data;

namespace Norvia.Infrastructure.Persistence.Repositorios.Archivos;

public sealed class ObtenerUrlDescargaRepositorio(NorviaDbContext db) : IObtenerUrlDescargaRepositorio
{
    public Task<Archivo?> BuscarArchivoAsync(Guid archivoId, CancellationToken ct) =>
        db.Archivo.Include(a => a.TipoArchivo).FirstOrDefaultAsync(a => a.Id == archivoId, ct);

    public Task<short> RolDelVinculoAsync(Guid vinculoId, CancellationToken ct) =>
        db.VinculoEmpresa.AsNoTracking()
            .Where(v => v.Id == vinculoId)
            .Select(v => v.RolId)
            .SingleAsync(ct);

    public async Task<ContextoArchivo?> ObtenerContextoAsync(Guid archivoId, CancellationToken ct)
    {
        // Tarea
        var tarea = await db.ArchivoTarea
            .AsNoTracking()
            .Where(at => at.ArchivoId == archivoId)
            .Select(at => new { at.TareaId, at.Tarea.ResponsableId, Completada = at.Tarea.Estado == EstadoTarea.Completada })
            .FirstOrDefaultAsync(ct);
        if (tarea is not null)
            return new ContextoArchivoTarea(tarea.TareaId, tarea.ResponsableId, tarea.Completada);

        // Accidente
        var acc = await db.ArchivoAccidente
            .AsNoTracking()
            .Where(aa => aa.ArchivoId == archivoId)
            .Select(aa => aa.AccidenteId)
            .FirstOrDefaultAsync(ct);
        if (acc != default)
            return new ContextoArchivoEvento(acc);

        // Documento
        var doc = await db.ArchivoDocumento
            .AsNoTracking()
            .Where(ad => ad.ArchivoId == archivoId)
            .Select(ad => new { ad.DocumentoId })
            .FirstOrDefaultAsync(ct);
        if (doc is not null)
        {
            var estaVigente = await db.VersionDocumento.AnyAsync(
                v => v.DocumentoId == doc.DocumentoId
                    && v.Estado == EstadoVersionDocumento.Vigente, ct);
            return new ContextoArchivoDocumento(doc.DocumentoId, estaVigente);
        }

        // Vínculo
        var vinc = await db.ArchivoVinculo
            .AsNoTracking()
            .Where(av => av.ArchivoId == archivoId)
            .Select(av => new { av.VinculoEmpresaId, av.Archivo.TipoArchivo.Codigo })
            .FirstOrDefaultAsync(ct);
        if (vinc is not null)
            return new ContextoArchivoVinculo(vinc.VinculoEmpresaId,
                vinc.Codigo == TipoArchivoCatalogo.CodigoFotografia);

        return null;
    }
}
