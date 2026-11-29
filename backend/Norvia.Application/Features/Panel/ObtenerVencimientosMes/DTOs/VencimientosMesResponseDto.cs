using Norvia.Domain.Enums;

namespace Norvia.Application.Features.Panel.ObtenerVencimientosMes.DTOs;

/// <summary>Recordatorios fijos del reglamento; la web pone el texto y Norvia no registra nada.</summary>
public enum RecordatorioMes
{
    /// <summary>Art. 24: la comisión se reúne al menos una vez al mes. Solo si la empresa está obligada a tenerla.</summary>
    ReunionMensualComision,

    /// <summary>Art. 25.o: el informe anual de la comisión se presenta en la última quincena de noviembre.</summary>
    InformeAnual
}

/// <summary>
/// Una tarea pendiente o en progreso que vence en el mes. <paramref name="Vencida"/>: la fecha límite ya pasó en hora
/// de Honduras, la misma regla que Mis tareas y el panel. <paramref name="ResponsableNombre"/> es <c>null</c> sin responsable.
/// </summary>
public sealed record TareaVencimientoDto(
    Guid Id,
    string Titulo,
    DateOnly FechaLimite,
    EstadoTarea Estado,
    bool Vencida,
    string? ResponsableNombre);

/// <summary>
/// Lo que vence en <paramref name="Mes"/> (HU-089): las tareas ordenadas por fecha, si la empresa está obligada a tener
/// comisión (el cálculo de HU-028; <c>null</c> si falta el número de trabajadores) y los recordatorios del mes.
/// </summary>
public sealed record VencimientosMesResponseDto(
    string Mes,
    IReadOnlyList<TareaVencimientoDto> Tareas,
    bool? ComisionObligatoria,
    IReadOnlyList<RecordatorioMes> Recordatorios);
