using Microsoft.AspNetCore.Mvc;
using Norvia.API.Extensiones;
using Norvia.Application.Features.Archivos.DesactivarArchivo;
using Norvia.Application.Features.Archivos.ObtenerUrlDescarga;
using Norvia.Application.Features.Archivos.ObtenerUrlDescarga.DTOs;

namespace Norvia.API.Controllers;

/// <summary>Operaciones transversales sobre archivos: descarga y desactivación (D14).</summary>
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
}
