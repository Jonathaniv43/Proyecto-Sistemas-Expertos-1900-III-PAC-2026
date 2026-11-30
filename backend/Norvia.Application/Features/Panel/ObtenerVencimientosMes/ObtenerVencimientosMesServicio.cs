using System.Globalization;
using Norvia.Application.Common.CasosDeUso;
using Norvia.Application.Common.Interfaces;
using Norvia.Application.Common.Resultados;
using Norvia.Application.Features.Panel.ObtenerVencimientosMes.DTOs;
using Norvia.Domain.Entities.Empresas;

namespace Norvia.Application.Features.Panel.ObtenerVencimientosMes;

/// <summary>
/// HU-089: lo que vence en un mes, calculado al pedirlo (RN-52). Las tareas pendientes o en progreso con la fecha
/// límite en el mes, y los recordatorios del reglamento: la reunión mensual de la comisión (art. 24) si la empresa está
/// obligada a tenerla (RN-32, el cálculo de HU-028) y el informe anual (art. 25.o) en noviembre. Norvia no registra las
/// reuniones ni genera el informe. Honduras no tiene horario de verano: su hora es UTC−6.
/// </summary>
public sealed class ObtenerVencimientosMesServicio(
    IObtenerVencimientosMesRepositorio repositorio,
    ITenantActual sesion,
    IReloj reloj) : IServicioCasoDeUso
{
    private const int Noviembre = 11;

    public async Task<Resultado<VencimientosMesResponseDto>> EjecutarAsync(FiltroVencimientosDto filtro, CancellationToken ct)
    {
        var hoy = DateOnly.FromDateTime((await reloj.AhoraAsync(ct)).AddHours(-6));
        // El validador ya revisó el formato.
        var inicio = filtro.Mes is { } mes
            ? DateOnly.ParseExact(mes, FiltroVencimientosDto.FormatoMes, CultureInfo.InvariantCulture)
            : new DateOnly(hoy.Year, hoy.Month, 1);
        var fin = inicio.AddMonths(1).AddDays(-1);

        // Las consultas van una tras otra: comparten el mismo DbContext.
        var tareas = (await repositorio.TareasAsync(inicio, fin, ct))
            .OrderBy(t => t.FechaLimite).ThenBy(t => t.Titulo, StringComparer.CurrentCulture).ThenBy(t => t.Id)
            .Select(t => new TareaVencimientoDto(t.Id, t.Titulo, t.FechaLimite, t.Estado, t.FechaLimite < hoy, t.ResponsableNombre))
            .ToList();

        var trabajadores = sesion.EmpresaId is Guid empresaId ? await repositorio.TrabajadoresPermanentesAsync(empresaId, ct) : null;
        var comisionObligatoria = Empresa.ComisionObligatoria(trabajadores);

        var recordatorios = new List<RecordatorioMes>();
        if (comisionObligatoria == true) recordatorios.Add(RecordatorioMes.ReunionMensualComision);
        if (inicio.Month == Noviembre) recordatorios.Add(RecordatorioMes.InformeAnual);

        return new VencimientosMesResponseDto(
            inicio.ToString(FiltroVencimientosDto.FormatoMes, CultureInfo.InvariantCulture), tareas, comisionObligatoria, recordatorios);
    }
}
