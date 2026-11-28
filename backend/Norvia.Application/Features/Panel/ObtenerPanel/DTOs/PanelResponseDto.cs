using System.Text.Json.Serialization;

namespace Norvia.Application.Features.Panel.ObtenerPanel.DTOs;

/// <summary>
/// Panel de avance (HU-087): cifras de la empresa de la sesión calculadas al pedirlas, sin guardar nada (RN-52) y sin
/// datos personales. <paramref name="GeneradoEn"/> es la hora del cálculo, en UTC.
/// </summary>
public sealed record PanelResponseDto(
    DateTime GeneradoEn,
    RiesgosPanelDto Riesgos,
    PlanPanelDto Plan,
    EventosPanelDto Eventos,
    DocumentosPanelDto Documentos);

/// <summary>Riesgos confirmados por la clasificación de su última evaluación inicial, como la matriz (RN-16).</summary>
public sealed record RiesgosPorNivelDto(int Bajo, int Medio, int Alto, int Critico);

/// <summary>
/// Riesgos confirmados. <paramref name="AltosSinControl"/>: alto o crítico sin ningún control (RN-19).
/// <paramref name="ConEvaluacionResidual"/>: los que tienen al menos una evaluación residual.
/// </summary>
public sealed record RiesgosPanelDto(RiesgosPorNivelDto PorNivel, int SinEvaluar, int AltosSinControl, int ConEvaluacionResidual);

/// <summary>
/// Avance del plan de trabajo, sin las tareas canceladas. <paramref name="Vencidas"/>: pendientes o en progreso con la
/// fecha límite antes de hoy en Honduras. <paramref name="PorcentajeCompletado"/> es 0 si no hay tareas.
/// </summary>
public sealed record PlanPanelDto(int Total, int Pendientes, int EnProgreso, int Completadas, int Vencidas, int PorcentajeCompletado);

/// <summary>Eventos del año por tipo; las claves son los valores del tipo de evento.</summary>
public sealed record EventosPorTipoPanelDto(
    int Accidente,
    int Incidente,
    [property: JsonPropertyName("enfermedad_profesional")] int EnfermedadProfesional,
    [property: JsonPropertyName("condicion_insegura")] int CondicionInsegura);

/// <summary>Eventos ocurridos en <paramref name="Anio"/> (hora de Honduras), sin los descartados (RN-28).</summary>
public sealed record EventosPanelDto(int Anio, EventosPorTipoPanelDto PorTipo, int Abiertos, int EnInvestigacion);

/// <summary>
/// Documentos con una versión vigente, y documentos cuya versión más reciente está en borrador. Uno con vigente y un
/// borrador nuevo cuenta en los dos.
/// </summary>
public sealed record DocumentosPanelDto(int Vigentes, int EnBorrador);
