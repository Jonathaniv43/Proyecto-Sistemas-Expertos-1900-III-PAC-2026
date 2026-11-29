using Microsoft.EntityFrameworkCore;
using Norvia.Application.Features.Empresas;
using Norvia.Application.Features.Empresas.DesactivarLogoEmpresa;
using Norvia.Domain.Entities.Archivos;
using Norvia.Infrastructure.Data;

namespace Norvia.Infrastructure.Persistence.Repositorios.Empresas;

public sealed class DesactivarLogoEmpresaRepositorio(NorviaDbContext db) : IDesactivarLogoEmpresaRepositorio
{
    public Task<(bool Existe, string? ColorMarca)> BuscarColorAsync(Guid empresaId, CancellationToken ct) =>
        db.ColorDeEmpresaAsync(empresaId, ct);

    public async Task<IReadOnlyList<Archivo>> LogosActivosDelTipoAsync(string codigoTipo, CancellationToken ct) =>
        await db.LogosActivos().Where(a => a.TipoArchivo.Codigo == codigoTipo).ToListAsync(ct);

    public Task<IReadOnlyList<LogoActivo>> LogosActivosAsync(CancellationToken ct) => db.LogosActivosLecturaAsync(ct);
}
