using Microsoft.AspNetCore.Mvc;
using Norvia.API.Extensiones;
using Norvia.Application.Features.Archivos.Common.DTOs;
using Norvia.Application.Features.Archivos.DesactivarArchivo;
using Norvia.Application.Features.Archivos.ListarTiposArchivo;
using Norvia.Application.Features.Archivos.ObtenerUrlDescarga;
using Norvia.Application.Features.Archivos.ObtenerUrlDescarga.DTOs;
using Norvia.Domain.Enums;

namespace Norvia.API.Controllers;

/// <summary>Operaciones transversales sobre archivos: descarga, desactivación y catálogo de tipos (D14).</summary>
[ApiController]
[Route("api/archivos")]
public sealed class ArchivosController : ControllerBase
{
    /// <summary>HU-045/HU-100: URL prefirmada para descargar el archivo (expira en ~5 min).</summary>
    [HttpGet("{id:guid}/descarga")]
    [ProducesResponseType(typeof(UrlDescargaResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObtenerUrlDescarga(
        Guid id, [FromServices] ObtenerUrlDescargaServicio servicio, CancellationToken cancellationToken) =>
        (await servicio.EjecutarAsync(id, cancellationToken)).AHttp(this);

    /// <summary>HU-045/HU-100: desactiva (borrado lógico) un archivo de la empresa de la sesión.</summary>
    [HttpPatch("{id:guid}/estado")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Desactivar(
        Guid id, [FromServices] DesactivarArchivoServicio servicio, CancellationToken cancellationToken) =>
        (await servicio.EjecutarAsync(id, cancellationToken)).AHttp(this);

    /// <summary>Fase 2: tipos de archivo activos del catálogo para un recurso; lo usan los formularios de subida y el reporte de evento.</summary>
    [HttpGet("/api/tipos-archivo")]
    [ProducesResponseType(typeof(IReadOnlyList<TipoPermitidoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ListarTipos(
        [FromQuery] RecursoArchivo recurso,
        [FromServices] ListarTiposArchivoServicio servicio,
        CancellationToken cancellationToken) =>
        (await servicio.EjecutarAsync(recurso, cancellationToken)).AHttp(this);
}
