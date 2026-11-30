using Microsoft.EntityFrameworkCore;
using Norvia.Application.Features.Empresas;
using Norvia.Application.Features.Empresas.ActualizarColorMarca;
using Norvia.Domain.Entities.Empresas;
using Norvia.Infrastructure.Data;

namespace Norvia.Infrastructure.Persistence.Repositorios.Empresas;

// Empresa es tabla raíz: sin filtro global; el servicio pasa el Id de ITenantActual (RN-06).
public sealed class ActualizarColorMarcaRepositorio(NorviaDbContext db) : IActualizarColorMarcaRepositorio
{
    public Task<Empresa?> BuscarAsync(Guid empresaId, CancellationToken ct) =>
        db.Empresa.FirstOrDefaultAsync(e => e.Id == empresaId, ct);

    public Task<IReadOnlyList<LogoActivo>> LogosActivosAsync(CancellationToken ct) => db.LogosActivosLecturaAsync(ct);
}
