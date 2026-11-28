using Microsoft.EntityFrameworkCore;
using Norvia.Application.Features.Archivos.Common;
using Norvia.Application.Features.Archivos.Common.DTOs;
using Norvia.Domain.Entities.Catalogos;
using Norvia.Domain.Enums;
using Norvia.Infrastructure.Data;

namespace Norvia.Infrastructure.Persistence.Repositorios.Archivos;

public sealed class ArchivoValidatorRepositorio(NorviaDbContext db) : IArchivoValidatorRepositorio
{
    public Task<TipoArchivoCatalogo?> BuscarTipoArchivoAsync(string codigo, CancellationToken ct) =>
        db.TipoArchivo.FirstOrDefaultAsync(t => t.Codigo == codigo, ct);

    public async Task<IReadOnlyList<TipoPermitidoDto>> ListarTiposActivosAsync(RecursoArchivo recurso, CancellationToken ct) =>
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
