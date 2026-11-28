using Microsoft.AspNetCore.Mvc;
using Norvia.API.Extensiones;
using Norvia.Application.Features.Archivos.Common;
using Norvia.Application.Features.Archivos.Common.DTOs;
using Norvia.Application.Features.Archivos.ListarArchivosDocumento;
using Norvia.Application.Features.Archivos.SubirArchivoDocumento;
using Norvia.Application.Features.Documentos.AprobarDocumento;
using Norvia.Application.Features.Documentos.CrearVersionNueva;
using Norvia.Application.Features.Documentos.DTOs;
using Norvia.Application.Features.Documentos.EditarBorrador;
using Norvia.Application.Features.Documentos.EditarBorrador.DTOs;
using Norvia.Application.Features.Documentos.GenerarDocumento;
using Norvia.Application.Features.Documentos.GenerarDocumento.DTOs;
using Norvia.Application.Features.Documentos.ImprimirVigentes;
using Norvia.Application.Features.Documentos.ImprimirVigentes.DTOs;
using Norvia.Application.Features.Documentos.ListarDocumentos;
using Norvia.Application.Features.Documentos.ListarPlantillasDisponibles;
using Norvia.Application.Features.Documentos.ListarVersiones;
using Norvia.Application.Features.Documentos.ListarVigentes;
using Norvia.Application.Features.Documentos.ListarVigentes.DTOs;
using Norvia.Application.Features.Documentos.ObtenerDocumento;
using Norvia.Application.Features.Documentos.ObtenerVersion;
using Norvia.Application.Features.Documentos.ObtenerVigente;

namespace Norvia.API.Controllers;

/// <summary>Módulo Documentos (M9): políticas y procedimientos de la empresa (D13, HU-070 a HU-074 y HU-076).</summary>
[ApiController]
[Route("api/documentos")]
public sealed class DocumentosController : ControllerBase
{
    /// <summary>HU-070: plantillas activas del rubro de la empresa o de todos los rubros. Sin rubro en el perfil, 409.</summary>
    [HttpGet("plantillas")]
    [ProducesResponseType(typeof(IReadOnlyList<PlantillaDisponibleResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Plantillas([FromServices] ListarPlantillasDisponiblesServicio servicio, CancellationToken cancellationToken) =>
        (await servicio.EjecutarAsync(cancellationToken)).AHttp(this);

    /// <summary>HU-070: genera un documento desde una plantilla, con los datos de la empresa; queda como borrador (RN-49).</summary>
    [HttpPost("generacion")]
    [ProducesResponseType(typeof(DocumentoDetalleResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Generar(
        GenerarDocumentoRequestDto request, [FromServices] GenerarDocumentoServicio servicio, CancellationToken cancellationToken) =>
        (await servicio.EjecutarAsync(request, cancellationToken)).AHttpCreado(this);

    /// <summary>HU-070: los documentos de la empresa con el estado de su versión de trabajo, el último actualizado primero.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<DocumentoResumenResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar([FromServices] ListarDocumentosServicio servicio, CancellationToken cancellationToken) =>
        (await servicio.EjecutarAsync(cancellationToken)).AHttp(this);

    /// <summary>HU-070: un documento con su versión de trabajo y lo que falta completar.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(DocumentoDetalleResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Obtener(Guid id, [FromServices] ObtenerDocumentoServicio servicio, CancellationToken cancellationToken) =>
        (await servicio.EjecutarAsync(id, cancellationToken)).AHttp(this);

    /// <summary>HU-071: reemplaza el contenido del borrador. Solo el borrador se edita (RN-50); si no hay, 409.</summary>
    [HttpPut("{id:guid}/borrador")]
    [ProducesResponseType(typeof(DocumentoDetalleResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> EditarBorrador(
        Guid id, EditarBorradorRequestDto request, [FromServices] EditarBorradorServicio servicio, CancellationToken cancellationToken) =>
        (await servicio.EjecutarAsync(id, request, cancellationToken)).AHttp(this);

    /// <summary>
    /// HU-072: aprueba el borrador y lo deja vigente; la vigente anterior pasa a reemplazada (RN-51). Si es una política,
    /// avisa a los vínculos activos (RN-75). Sin borrador o con datos por completar, 409.
    /// </summary>
    [HttpPost("{id:guid}/aprobacion")]
    [ProducesResponseType(typeof(DocumentoDetalleResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Aprobar(Guid id, [FromServices] AprobarDocumentoServicio servicio, CancellationToken cancellationToken) =>
        (await servicio.EjecutarAsync(id, cancellationToken)).AHttp(this);

    /// <summary>HU-073: crea una versión nueva en borrador copiando el contenido de la vigente (RN-50).</summary>
    [HttpPost("{id:guid}/versiones")]
    [ProducesResponseType(typeof(DocumentoDetalleResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CrearVersion(
        Guid id, [FromServices] CrearVersionNuevaServicio servicio, CancellationToken cancellationToken) =>
        (await servicio.EjecutarAsync(id, cancellationToken)).AHttpCreado(this);

    /// <summary>HU-073: historial de versiones del documento, de la más reciente a la primera.</summary>
    [HttpGet("{id:guid}/versiones")]
    [ProducesResponseType(typeof(IReadOnlyList<VersionResumenResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ListarVersiones(
        Guid id, [FromServices] ListarVersionesServicio servicio, CancellationToken cancellationToken) =>
        (await servicio.EjecutarAsync(id, cancellationToken)).AHttp(this);

    /// <summary>HU-073: consulta de una versión concreta del documento (vigente, reemplazada o borrador).</summary>
    [HttpGet("{id:guid}/versiones/{versionId:guid}")]
    [ProducesResponseType(typeof(DocumentoDetalleResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObtenerVersion(
        Guid id, Guid versionId, [FromServices] ObtenerVersionServicio servicio, CancellationToken cancellationToken) =>
        (await servicio.EjecutarAsync(id, versionId, cancellationToken)).AHttp(this);

    /// <summary>HU-073b: sube un anexo al documento (multipart/form-data).</summary>
    [HttpPost("{id:guid}/archivos")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(ArchivoResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SubirArchivo(
        Guid id, IFormFile archivo, [FromForm] string codigoTipoArchivo,
        [FromServices] SubirArchivoDocumentoServicio servicio, CancellationToken cancellationToken)
    {
        using var stream = new MemoryStream();
        await archivo.CopyToAsync(stream, cancellationToken);
        stream.Seek(0, SeekOrigin.Begin);
        var comando = new SubirArchivoComando(stream, archivo.FileName, archivo.ContentType, archivo.Length, codigoTipoArchivo);
        return (await servicio.EjecutarAsync(id, comando, cancellationToken)).AHttpCreado(this);
    }

    /// <summary>HU-073b: anexos del documento.</summary>
    [HttpGet("{id:guid}/archivos")]
    [ProducesResponseType(typeof(ListaArchivosResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ListarArchivos(
        Guid id, [FromServices] ListarArchivosDocumentoServicio servicio, CancellationToken cancellationToken) =>
        (await servicio.EjecutarAsync(id, cancellationToken)).AHttp(this);

    /// <summary>HU-074: los documentos vigentes de la empresa, para todas las personas con vínculo; se buscan por título.</summary>
    [HttpGet("vigentes")]
    [ProducesResponseType(typeof(IReadOnlyList<DocumentoVigenteResumenResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Vigentes(
        [FromQuery] FiltrosVigentesDto filtros, [FromServices] ListarVigentesServicio servicio, CancellationToken cancellationToken) =>
        (await servicio.EjecutarAsync(filtros, cancellationToken)).AHttp(this);

    /// <summary>
    /// HU-076: todas las versiones vigentes con los datos de la empresa, para imprimirlas en un solo documento. Se declara
    /// antes que <c>vigentes/{id:guid}</c>; la restricción <c>guid</c> evita que "impresion" se tome como un id.
    /// </summary>
    [HttpGet("vigentes/impresion")]
    [ProducesResponseType(typeof(ImpresionDocumentosVigentesResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ImpresionVigentes(
        [FromServices] ImprimirVigentesServicio servicio, CancellationToken cancellationToken) =>
        (await servicio.EjecutarAsync(cancellationToken)).AHttp(this);

    /// <summary>HU-074: la versión vigente de un documento. Sin versión vigente (solo un borrador), 404.</summary>
    [HttpGet("vigentes/{id:guid}")]
    [ProducesResponseType(typeof(DocumentoVigenteResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Vigente(Guid id, [FromServices] ObtenerVigenteServicio servicio, CancellationToken cancellationToken) =>
        (await servicio.EjecutarAsync(id, cancellationToken)).AHttp(this);
}
