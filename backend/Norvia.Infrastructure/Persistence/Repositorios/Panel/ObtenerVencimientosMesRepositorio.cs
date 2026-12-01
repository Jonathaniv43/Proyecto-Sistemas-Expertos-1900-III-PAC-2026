using Microsoft.EntityFrameworkCore;
using Norvia.Application.Features.Panel.ObtenerVencimientosMes;
using Norvia.Domain.Enums;
using Norvia.Infrastructure.Data;

namespace Norvia.Infrastructure.Persistence.Repositorios.Panel;

// Tarea y VinculoEmpresa son tablas de empresa: el filtro global limita a la empresa de la sesión.
// Empresa es la tabla raíz, sin filtro: el servicio pasa el Id de ITenantActual (RN-06).
public sealed class ObtenerVencimientosMesRepositorio(NorviaDbContext db) : IObtenerVencimientosMesRepositorio
{
    public async Task<IReadOnlyList<TareaDelMes>> TareasAsync(DateOnly desde, DateOnly hasta, CancellationToken ct)
    {
        // Usa el índice parcial (EmpresaId, FechaLimite) de las pendientes y en progreso.
        var filas = await db.Tarea.AsNoTracking()
            .Where(t => (t.Estado == EstadoTarea.Pendiente || t.Estado == EstadoTarea.EnProgreso)
                && t.FechaLimite >= desde && t.FechaLimite <= hasta)
            .Select(t => new
            {
                t.Id, t.Titulo, FechaLimite = t.FechaLimite!.Value, t.Estado,
                Responsable = t.Responsable != null ? t.Responsable.Persona : null
            })
            .ToListAsync(ct);
        // NombreCompleto se arma en C# con las cuatro columnas del nombre.
        return filas.Select(f => new TareaDelMes(f.Id, f.Titulo, f.FechaLimite, f.Estado, f.Responsable?.NombreCompleto)).ToList();
    }

    public Task<int?> TrabajadoresPermanentesAsync(Guid empresaId, CancellationToken ct) =>
        db.Empresa.AsNoTracking().Where(e => e.Id == empresaId).Select(e => e.TrabajadoresPermanentes).FirstOrDefaultAsync(ct);
}
