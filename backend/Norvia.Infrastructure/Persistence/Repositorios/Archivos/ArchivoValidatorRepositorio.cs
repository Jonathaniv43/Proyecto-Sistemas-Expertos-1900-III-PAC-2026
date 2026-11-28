using Microsoft.EntityFrameworkCore;
using Norvia.Application.Features.Archivos.Common;
using Norvia.Domain.Entities.Catalogos;
using Norvia.Infrastructure.Data;

namespace Norvia.Infrastructure.Persistence.Repositorios.Archivos;

public sealed class ArchivoValidatorRepositorio(NorviaDbContext db) : IArchivoValidatorRepositorio
{
    public Task<TipoArchivoCatalogo?> BuscarTipoArchivoAsync(string codigo, CancellationToken ct) =>
        db.TipoArchivo.FirstOrDefaultAsync(t => t.Codigo == codigo, ct);
}
