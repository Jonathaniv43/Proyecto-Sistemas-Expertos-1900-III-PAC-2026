using Norvia.Application.Common.CasosDeUso;
using Norvia.Application.Common.Interfaces;
using Norvia.Application.Common.Resultados;
using Norvia.Application.Features.Panel.ObtenerPanel.DTOs;
using Norvia.Domain.Entities.Riesgos;
using Norvia.Domain.Enums;

namespace Norvia.Application.Features.Panel.ObtenerPanel;

/// <summary>
/// HU-087: cómo va la gestión de SST de la empresa, con las cifras calculadas al pedirlas (RN-52).
/// <list type="bullet">
/// <item>Riesgos: solo los confirmados, por su última evaluación inicial, como la matriz (RN-16, RN-19).</item>
/// <item>Plan: sin las canceladas; "vencida" es la misma regla que Mis tareas y el plan (fecha límite antes de hoy en Honduras).</item>
/// <item>Eventos: los ocurridos en el año en curso de Honduras, sin los descartados (RN-28), como HU-052.</item>
/// </list>
/// Honduras no tiene horario de verano: su hora es UTC−6.
/// </summary>
public sealed class ObtenerPanelServicio(IObtenerPanelRepositorio repositorio, IReloj reloj) : IServicioCasoDeUso
{
    private static readonly TimeSpan DiferenciaHonduras = TimeSpan.FromHours(6);

    public async Task<Resultado<PanelResponseDto>> EjecutarAsync(CancellationToken ct)
    {
        var ahora = await reloj.AhoraAsync(ct);
        var hoy = DateOnly.FromDateTime(ahora - DiferenciaHonduras);

        // Las consultas van una tras otra: comparten el mismo DbContext.
        var riesgos = Riesgos(await repositorio.RiesgosConfirmadosAsync(ct));
        var plan = Plan(await repositorio.TareasPorEstadoAsync(ct), await repositorio.TareasVencidasAsync(hoy, ct));

        var desdeUtc = new DateTime(hoy.Year, 1, 1, 0, 0, 0, DateTimeKind.Utc) + DiferenciaHonduras;
        var eventos = Eventos(hoy.Year, await repositorio.EventosAsync(desdeUtc, desdeUtc.AddYears(1), ct));

        var (vigentes, enBorrador) = await repositorio.DocumentosAsync(ct);

        return new PanelResponseDto(ahora, riesgos, plan, eventos, new DocumentosPanelDto(vigentes, enBorrador));
    }

    private static RiesgosPanelDto Riesgos(IReadOnlyList<RiesgoParaContar> riesgos)
    {
        var niveles = riesgos
            .Where(r => r.Probabilidad is not null && r.Severidad is not null)
            .Select(r => EvaluacionRiesgo.Clasificar(r.Probabilidad!.Value * r.Severidad!.Value))
            .ToList();
        int Contar(ClasificacionRiesgo c) => niveles.Count(n => n == c);

        return new RiesgosPanelDto(
            new RiesgosPorNivelDto(Contar(ClasificacionRiesgo.Bajo), Contar(ClasificacionRiesgo.Medio),
                Contar(ClasificacionRiesgo.Alto), Contar(ClasificacionRiesgo.Critico)),
            riesgos.Count(r => r.Probabilidad is null || r.Severidad is null),
            riesgos.Count(r => r.Probabilidad * r.Severidad >= 10 && !r.TieneControles), // RN-19
            riesgos.Count(r => r.TieneResidual));
    }

    private static PlanPanelDto Plan(IReadOnlyList<TareasPorEstado> porEstado, int vencidas)
    {
        int Contar(EstadoTarea e) => porEstado.Where(x => x.Estado == e).Sum(x => x.Cantidad);
        var pendientes = Contar(EstadoTarea.Pendiente);
        var enProgreso = Contar(EstadoTarea.EnProgreso);
        var completadas = Contar(EstadoTarea.Completada);
        var total = pendientes + enProgreso + completadas; // las canceladas no cuentan
        var porcentaje = total == 0 ? 0 : (int)Math.Round(completadas * 100.0 / total, MidpointRounding.AwayFromZero);
        return new PlanPanelDto(total, pendientes, enProgreso, completadas, vencidas, porcentaje);
    }

    private static EventosPanelDto Eventos(int anio, IReadOnlyList<EventosPorTipoYEstado> eventos)
    {
        int PorTipo(TipoAccidente t) => eventos.Where(e => e.Tipo == t).Sum(e => e.Cantidad);
        int PorEstado(EstadoAccidente s) => eventos.Where(e => e.Estado == s).Sum(e => e.Cantidad);

        return new EventosPanelDto(
            anio,
            new EventosPorTipoPanelDto(PorTipo(TipoAccidente.Accidente), PorTipo(TipoAccidente.Incidente),
                PorTipo(TipoAccidente.EnfermedadProfesional), PorTipo(TipoAccidente.CondicionInsegura)),
            PorEstado(EstadoAccidente.Abierto),
            PorEstado(EstadoAccidente.EnInvestigacion));
    }
}
