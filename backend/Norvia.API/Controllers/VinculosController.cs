using Microsoft.AspNetCore.Mvc;
using Norvia.API.Extensiones;
using Norvia.Application.Features.Archivos.Common;
using Norvia.Application.Features.Archivos.Common.DTOs;
using Norvia.Application.Features.Archivos.ListarArchivosVinculo;
using Norvia.Application.Features.Archivos.SubirArchivoVinculo;
using Norvia.Application.Features.Vinculos.ActualizarVinculo;
using Norvia.Application.Features.Vinculos.ActualizarVinculo.DTOs;
using Norvia.Application.Features.Vinculos.CrearEncuestado;
using Norvia.Application.Features.Vinculos.CrearEncuestado.DTOs;
using Norvia.Application.Features.Vinculos.CrearEncuestadosLote;
using Norvia.Application.Features.Vinculos.CrearEncuestadosLote.DTOs;
using Norvia.Application.Features.Vinculos.CrearVinculo;
using Norvia.Application.Features.Vinculos.CrearVinculo.DTOs;
using Norvia.Application.Features.Vinculos.DTOs;
using Norvia.Application.Features.Vinculos.ListarVinculos;
using Norvia.Application.Features.Vinculos.ObtenerVinculo;
using Norvia.Domain.Enums;

namespace Norvia.API.Controllers;

/// <summary>Módulo Vinculos: acceso de las personas a la empresa de la sesión.</summary>
[ApiController]
[Route("api/vinculos")]
public sealed class VinculosController : ControllerBase
{
    /// <summary>HU-021: personas con acceso a la empresa. Filtros opcionales por estado y rol.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<VinculoResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar(
        [FromQuery] EstadoVinculo? estado, [FromQuery] string? rolCodigo,
        [FromServices] ListarVinculosServicio servicio, CancellationToken cancellationToken) =>
        Ok(await servicio.EjecutarAsync(estado, rolCodigo, cancellationToken));

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(VinculoResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Obtener(
        Guid id, [FromServices] ObtenerVinculoServicio servicio, CancellationToken cancellationToken) =>
        (await servicio.EjecutarAsync(id, cancellationToken)).AHttp(this);

    /// <summary>HU-020: agrega una persona a la empresa con un rol, creando o reutilizando su cuenta.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(CrearVinculoResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Crear(
        CrearVinculoRequestDto request, [FromServices] CrearVinculoServicio servicio, CancellationToken cancellationToken) =>
        (await servicio.EjecutarAsync(request, cancellationToken)).AHttpCreado(this);

    /// <summary>HU-021: cambia el rol o el estado (con motivo e historial).</summary>
    [HttpPatch("{id:guid}")]
    [ProducesResponseType(typeof(VinculoResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Actualizar(
        Guid id, ActualizarVinculoRequestDto request, [FromServices] ActualizarVinculoServicio servicio,
        CancellationToken cancellationToken) =>
        (await servicio.EjecutarAsync(id, request, cancellationToken)).AHttp(this);

    /// <summary>HU-115: alta individual de un encuestado (rol fijo).</summary>
    [HttpPost("encuestados")]
    [ProducesResponseType(typeof(CrearEncuestadoResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CrearEncuestado(
        CrearEncuestadoRequestDto request, [FromServices] CrearEncuestadoServicio servicio,
        CancellationToken cancellationToken) =>
        (await servicio.EjecutarAsync(request, cancellationToken)).AHttpCreado(this);

    /// <summary>HU-023: sube una fotografía o documento de identidad del vínculo (multipart/form-data).</summary>
    [HttpPost("{id:guid}/archivos")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(ArchivoResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SubirArchivo(
        Guid id, IFormFile archivo, [FromForm] string codigoTipoArchivo,
        [FromServices] SubirArchivoVinculoServicio servicio, CancellationToken cancellationToken)
    {
        using var stream = new MemoryStream();
        await archivo.CopyToAsync(stream, cancellationToken);
        stream.Seek(0, SeekOrigin.Begin);
        var comando = new SubirArchivoComando(stream, archivo.FileName, archivo.ContentType, archivo.Length, codigoTipoArchivo);
        return (await servicio.EjecutarAsync(id, comando, cancellationToken)).AHttpCreado(this);
    }

    /// <summary>HU-023: archivos del vínculo (fotografías y documentos de identidad).</summary>
    [HttpGet("{id:guid}/archivos")]
    [ProducesResponseType(typeof(IReadOnlyList<ArchivoResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ListarArchivos(
        Guid id, [FromServices] ListarArchivosVinculoServicio servicio, CancellationToken cancellationToken) =>
        (await servicio.EjecutarAsync(id, cancellationToken)).AHttp(this);

    /// <summary>HU-115: alta de encuestados por lote; informa las filas con problemas y sigue con las demás.</summary>
    [HttpPost("encuestados/lote")]
    [ProducesResponseType(typeof(CrearEncuestadosLoteResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CrearEncuestadosLote(
        CrearEncuestadosLoteRequestDto request, [FromServices] CrearEncuestadosLoteServicio servicio,
        CancellationToken cancellationToken) =>
        StatusCode(StatusCodes.Status201Created, await servicio.EjecutarAsync(request, cancellationToken));
}
