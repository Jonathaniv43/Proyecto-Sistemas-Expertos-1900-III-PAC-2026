using Microsoft.EntityFrameworkCore;
using Norvia.Application.Features.Empresas.RestablecerMarcaEmpresa;
using Norvia.Domain.Entities.Archivos;
using Norvia.Domain.Entities.Empresas;
using Norvia.Infrastructure.Data;

namespace Norvia.Infrastructure.Persistence.Repositorios.Empresas;

public sealed class RestablecerMarcaEmpresaRepositorio(NorviaDbContext db) : IRestablecerMarcaEmpresaRepositorio
{
    public Task<Empresa?> BuscarAsync(Guid empresaId, CancellationToken ct) =>
        db.Empresa.FirstOrDefaultAsync(e => e.Id == empresaId, ct);

    public async Task<IReadOnlyList<Archivo>> LogosActivosAsync(CancellationToken ct) =>
        await db.LogosActivos().ToListAsync(ct);
}
