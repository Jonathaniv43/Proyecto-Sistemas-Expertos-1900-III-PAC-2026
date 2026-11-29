using Microsoft.AspNetCore.Mvc;
using Norvia.API.Extensiones;
using Norvia.Application.Features.Panel.ObtenerPanel;
using Norvia.Application.Features.Panel.ObtenerPanel.DTOs;
using Norvia.Application.Features.Panel.ObtenerVencimientosMes;
using Norvia.Application.Features.Panel.ObtenerVencimientosMes.DTOs;

namespace Norvia.API.Controllers;

/// <summary>Módulo Panel de avance (M12).</summary>
[ApiController]
[Route("api/panel")]
public sealed class PanelController : ControllerBase
{
    /// <summary>HU-087: las cifras de riesgos, plan, eventos del año y documentos, calculadas al pedirlas.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(PanelResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Obtener([FromServices] ObtenerPanelServicio servicio, CancellationToken cancellationToken) =>
        (await servicio.EjecutarAsync(cancellationToken)).AHttp(this);

    /// <summary>HU-089: las tareas que vencen en el mes (<c>?mes=yyyy-MM</c>, por defecto el actual) y los recordatorios.</summary>
    [HttpGet("vencimientos")]
    [ProducesResponseType(typeof(VencimientosMesResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Vencimientos(
        [FromQuery] FiltroVencimientosDto filtro,
        [FromServices] ObtenerVencimientosMesServicio servicio,
        CancellationToken cancellationToken) =>
        (await servicio.EjecutarAsync(filtro, cancellationToken)).AHttp(this);
}
