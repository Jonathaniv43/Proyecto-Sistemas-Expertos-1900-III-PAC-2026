using Microsoft.EntityFrameworkCore;
using Norvia.Application.Features.Empresas;
using Norvia.Domain.Entities.Archivos;
using Norvia.Infrastructure.Data;

namespace Norvia.Infrastructure.Persistence.Repositorios.Empresas;

/// <summary>
/// Consultas que repiten los repositorios de la marca (HU-121). ArchivoEmpresa y Archivo son tablas de empresa: el
/// filtro global ya limita a la empresa de la sesión.
/// </summary>
internal static class ConsultasMarcaEmpresa
{
    public static async Task<(bool Existe, string? ColorMarca)> ColorDeEmpresaAsync(
        this NorviaDbContext db, Guid empresaId, CancellationToken ct)
    {
        var fila = await db.Empresa.AsNoTracking()
            .Where(e => e.Id == empresaId)
            .Select(e => new { e.ColorMarca })
            .SingleOrDefaultAsync(ct);
        return fila is null ? (false, null) : (true, fila.ColorMarca);
    }

    /// <summary>Archivos de logo activos, con seguimiento para desactivarlos.</summary>
    public static IQueryable<Archivo> LogosActivos(this NorviaDbContext db) =>
        db.ArchivoEmpresa
            .Select(ae => ae.Archivo)
            .Where(a => a.Activo);

    public static async Task<IReadOnlyList<LogoActivo>> LogosActivosLecturaAsync(this NorviaDbContext db, CancellationToken ct) =>
        await db.LogosActivos().AsNoTracking()
            .OrderByDescending(a => a.FechaSubida)
            .Select(a => new LogoActivo(
                a.TipoArchivo.Codigo, a.Id, a.ClaveObjeto, a.NombreOriginal, a.TipoContenido, a.TamanoBytes))
            .ToListAsync(ct);
}
