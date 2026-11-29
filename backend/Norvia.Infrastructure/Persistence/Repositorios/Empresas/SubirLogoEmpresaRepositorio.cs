using Microsoft.EntityFrameworkCore;
using Norvia.Application.Features.Empresas;
using Norvia.Application.Features.Empresas.SubirLogoEmpresa;
using Norvia.Domain.Entities.Archivos;
using Norvia.Infrastructure.Data;

namespace Norvia.Infrastructure.Persistence.Repositorios.Empresas;

public sealed class SubirLogoEmpresaRepositorio(NorviaDbContext db) : ISubirLogoEmpresaRepositorio
{
    public Task<(bool Existe, string? ColorMarca)> BuscarColorAsync(Guid empresaId, CancellationToken ct) =>
        db.ColorDeEmpresaAsync(empresaId, ct);

    public async Task<IReadOnlyList<Archivo>> LogosActivosDelTipoAsync(Guid tipoArchivoId, CancellationToken ct) =>
        await db.LogosActivos().Where(a => a.TipoArchivoId == tipoArchivoId).ToListAsync(ct);

    public Task AgregarAsync(Archivo archivo, ArchivoEmpresa enlace, CancellationToken ct)
    {
        db.Archivo.Add(archivo);
        db.ArchivoEmpresa.Add(enlace);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<LogoActivo>> LogosActivosAsync(CancellationToken ct) => db.LogosActivosLecturaAsync(ct);
}
