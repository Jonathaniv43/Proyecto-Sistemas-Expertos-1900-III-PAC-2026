using Norvia.Domain.Enums;

namespace Norvia.Application.Features.Panel.ObtenerVencimientosMes;

public sealed record TareaDelMes(Guid Id, string Titulo, DateOnly FechaLimite, EstadoTarea Estado, string? ResponsableNombre);

/// <summary>Las tareas se leen de la empresa de la sesión (filtro global).</summary>
public interface IObtenerVencimientosMesRepositorio
{
    /// <summary>Tareas pendientes o en progreso con la fecha límite en [desde, hasta], con el nombre de su responsable.</summary>
    Task<IReadOnlyList<TareaDelMes>> TareasAsync(DateOnly desde, DateOnly hasta, CancellationToken ct);

    /// <summary>El número de trabajadores permanentes de la empresa, del que sale la comisión (HU-028).</summary>
    Task<int?> TrabajadoresPermanentesAsync(Guid empresaId, CancellationToken ct);
}
