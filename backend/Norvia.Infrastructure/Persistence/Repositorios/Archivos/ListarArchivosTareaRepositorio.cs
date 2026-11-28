using Microsoft.EntityFrameworkCore;
using Norvia.Application.Features.Archivos.Common.DTOs;
using Norvia.Application.Features.Archivos.ListarArchivosTarea;
using Norvia.Domain.Entities.Plan;
using Norvia.Infrastructure.Data;

namespace Norvia.Infrastructure.Persistence.Repositorios.Archivos;

public sealed class ListarArchivosTareaRepositorio(NorviaDbContext db) : IListarArchivosTareaRepositorio
{
    public Task<Tarea?> BuscarTareaAsync(Guid tareaId, CancellationToken ct) =>
        db.Tarea.AsNoTracking().FirstOrDefaultAsync(t => t.Id == tareaId, ct);

    public Task<short> RolDelVinculoAsync(Guid vinculoId, CancellationToken ct) =>
        db.VinculoEmpresa.AsNoTracking()
            .Where(v => v.Id == vinculoId)
            .Select(v => v.RolId)
            .SingleAsync(ct);

    public async Task<IReadOnlyList<ArchivoResponseDto>> ListarAsync(Guid tareaId, CancellationToken ct) =>
        await db.ArchivoTarea
            .AsNoTracking()
            .Where(at => at.TareaId == tareaId && at.Archivo.Activo)
            .Select(at => new ArchivoResponseDto(
                at.Archivo.Id,
                at.Archivo.NombreOriginal,
                at.Archivo.TipoContenido,
                at.Archivo.TamanoBytes,
                at.Archivo.FechaSubida,
                at.Archivo.TipoArchivo.Codigo,
                at.Archivo.Activo))
            .ToListAsync(ct);
}
