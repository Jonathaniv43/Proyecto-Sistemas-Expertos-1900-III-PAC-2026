using Norvia.Domain.Enums;

namespace Norvia.Application.Features.Panel.ObtenerPanel;

/// <summary>Un riesgo confirmado con lo mínimo para contarlo: su última evaluación inicial y si tiene controles o residual.</summary>
public sealed record RiesgoParaContar(short? Probabilidad, short? Severidad, bool TieneControles, bool TieneResidual);

public sealed record TareasPorEstado(EstadoTarea Estado, int Cantidad);

public sealed record EventosPorTipoYEstado(TipoAccidente Tipo, EstadoAccidente Estado, int Cantidad);

/// <summary>Todo se lee de la empresa de la sesión (filtro global) y sin datos de personas.</summary>
public interface IObtenerPanelRepositorio
{
    /// <summary>Riesgos en estado confirmado, con su última evaluación inicial (la que usa la matriz).</summary>
    Task<IReadOnlyList<RiesgoParaContar>> RiesgosConfirmadosAsync(CancellationToken ct);

    /// <summary>Cuántas tareas hay en cada estado, canceladas incluidas.</summary>
    Task<IReadOnlyList<TareasPorEstado>> TareasPorEstadoAsync(CancellationToken ct);

    /// <summary>Tareas pendientes o en progreso con la fecha límite antes de <paramref name="hoy"/>.</summary>
    Task<int> TareasVencidasAsync(DateOnly hoy, CancellationToken ct);

    /// <summary>Eventos no descartados ocurridos en [desdeUtc, hastaUtc), agrupados por tipo y estado.</summary>
    Task<IReadOnlyList<EventosPorTipoYEstado>> EventosAsync(DateTime desdeUtc, DateTime hastaUtc, CancellationToken ct);

    /// <summary>Documentos con una versión vigente y documentos cuya versión más reciente es un borrador.</summary>
    Task<(int Vigentes, int EnBorrador)> DocumentosAsync(CancellationToken ct);
}
