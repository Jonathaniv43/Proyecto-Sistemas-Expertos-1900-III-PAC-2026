using Norvia.Application.Features.Empresas;
using Norvia.Application.Features.Empresas.ObtenerMarcaEmpresa;
using Norvia.Infrastructure.Data;

namespace Norvia.Infrastructure.Persistence.Repositorios.Empresas;

public sealed class ObtenerMarcaEmpresaRepositorio(NorviaDbContext db) : IObtenerMarcaEmpresaRepositorio
{
    public Task<(bool Existe, string? ColorMarca)> BuscarColorAsync(Guid empresaId, CancellationToken ct) =>
        db.ColorDeEmpresaAsync(empresaId, ct);

    public Task<IReadOnlyList<LogoActivo>> LogosActivosAsync(CancellationToken ct) => db.LogosActivosLecturaAsync(ct);
}
