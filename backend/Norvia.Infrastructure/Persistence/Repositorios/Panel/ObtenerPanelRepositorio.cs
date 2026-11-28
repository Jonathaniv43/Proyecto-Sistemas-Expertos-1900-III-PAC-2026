using Microsoft.EntityFrameworkCore;
using Norvia.Application.Features.Panel.ObtenerPanel;
using Norvia.Domain.Enums;
using Norvia.Infrastructure.Data;

namespace Norvia.Infrastructure.Persistence.Repositorios.Panel;

// RiesgoEmpresa, Tarea, Accidente y Documento son tablas de empresa: el filtro global limita a la empresa de la sesión.
// Solo se leen estados, tipos y cifras; nada que identifique a una persona.
public sealed class ObtenerPanelRepositorio(NorviaDbContext db) : IObtenerPanelRepositorio
{
    public async Task<IReadOnlyList<RiesgoParaContar>> RiesgosConfirmadosAsync(CancellationToken ct)
    {
        var filas = await db.RiesgoEmpresa.AsNoTracking()
            .Where(r => r.Estado == EstadoRiesgo.Confirmado)
            .Select(r => new
            {
                // La misma evaluación que usa la matriz (ObtenerMatrizRepositorio): la inicial más reciente.
                Inicial = r.Evaluaciones.Where(e => e.Tipo == TipoEvaluacion.Inicial)
                    .OrderByDescending(e => e.EvaluadoEn).ThenByDescending(e => e.Id)
                    .Select(e => new { P = (short?)e.Probabilidad, S = (short?)e.Severidad })
                    .FirstOrDefault(),
                TieneControles = r.Controles.Any(),
                TieneResidual = r.Evaluaciones.Any(e => e.Tipo == TipoEvaluacion.Residual)
            })
            .ToListAsync(ct);
        return filas.Select(x => new RiesgoParaContar(x.Inicial?.P, x.Inicial?.S, x.TieneControles, x.TieneResidual)).ToList();
    }

    public async Task<IReadOnlyList<TareasPorEstado>> TareasPorEstadoAsync(CancellationToken ct) =>
        await db.Tarea.AsNoTracking()
            .GroupBy(t => t.Estado)
            .Select(g => new TareasPorEstado(g.Key, g.Count()))
            .ToListAsync(ct);

    public Task<int> TareasVencidasAsync(DateOnly hoy, CancellationToken ct) =>
        db.Tarea.AsNoTracking()
            .CountAsync(t => (t.Estado == EstadoTarea.Pendiente || t.Estado == EstadoTarea.EnProgreso) && t.FechaLimite < hoy, ct);

    public async Task<IReadOnlyList<EventosPorTipoYEstado>> EventosAsync(DateTime desdeUtc, DateTime hastaUtc, CancellationToken ct) =>
        await db.Accidente.AsNoTracking()
            .Where(a => a.Estado != EstadoAccidente.Descartado && a.FechaHoraEvento >= desdeUtc && a.FechaHoraEvento < hastaUtc)
            .GroupBy(a => new { a.Tipo, a.Estado })
            .Select(g => new EventosPorTipoYEstado(g.Key.Tipo, g.Key.Estado, g.Count()))
            .ToListAsync(ct);

    public async Task<(int Vigentes, int EnBorrador)> DocumentosAsync(CancellationToken ct)
    {
        var vigentes = await db.Documento.AsNoTracking()
            .CountAsync(d => d.Versiones.Any(v => v.Estado == EstadoVersionDocumento.Vigente), ct);
        var enBorrador = await db.Documento.AsNoTracking()
            .CountAsync(d => d.Versiones.Any(v => v.Estado == EstadoVersionDocumento.Borrador
                && !d.Versiones.Any(o => o.NumeroVersion > v.NumeroVersion)), ct);
        return (vigentes, enBorrador);
    }
}
