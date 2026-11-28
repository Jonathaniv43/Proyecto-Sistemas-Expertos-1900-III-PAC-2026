using Microsoft.EntityFrameworkCore;
using Norvia.Application.Features.Archivos.Common.DTOs;
using Norvia.Application.Features.Archivos.ListarTiposArchivo;
using Norvia.Domain.Enums;
using Norvia.Infrastructure.Data;

namespace Norvia.Infrastructure.Persistence.Repositorios.Archivos;

public sealed class ListarTiposArchivoRepositorio(NorviaDbContext db) : IListarTiposArchivoRepositorio
{
    public async Task<IReadOnlyList<TipoPermitidoDto>> ListarActivosPorRecursoAsync(
        RecursoArchivo recurso, CancellationToken ct) =>
        await db.TipoArchivo
            .AsNoTracking()
            .Where(t => t.Activo && t.Recurso == recurso)
            .Select(t => new TipoPermitidoDto(
                t.Codigo,
                t.Nombre,
                t.TiposContenido,
                t.TamanoMaximoMb,
                t.MaximoPorRecurso))
            .ToListAsync(ct);
}
