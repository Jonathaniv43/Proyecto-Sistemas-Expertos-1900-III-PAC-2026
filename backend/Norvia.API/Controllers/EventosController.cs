using Microsoft.AspNetCore.Mvc;
using Norvia.API.Extensiones;
using Norvia.Application.Features.Archivos.Common;
using Norvia.Application.Features.Archivos.Common.DTOs;
using Norvia.Application.Features.Archivos.ListarArchivosEvento;
using Norvia.Application.Features.Eventos.ListarEventos;
using Norvia.Application.Features.Eventos.ListarEventos.DTOs;
using Norvia.Application.Features.Eventos.ObtenerEvento;
using Norvia.Application.Features.Eventos.DTOs;
using Norvia.Application.Features.Eventos.ReportarEvento;
using Norvia.Application.Features.Eventos.ReportarEvento.DTOs;
using Norvia.Application.Features.Eventos.CerrarEvento;
using Norvia.Application.Features.Eventos.CrearMedidaCorrectiva;
using Norvia.Application.Features.Eventos.CrearMedidaCorrectiva.DTOs;
using Norvia.Application.Features.Eventos.ListarMedidasCorrectivas;
using Norvia.Application.Features.Eventos.ListarRiesgosDelEvento;
using Norvia.Application.Features.Eventos.ListarRiesgosDelEvento.DTOs;
using Norvia.Application.Features.Eventos.ObtenerEstadisticas;
using Norvia.Application.Features.Eventos.ObtenerEstadisticas.DTOs;
using Norvia.Application.Features.Eventos.DescartarEvento;
using Norvia.Application.Features.Eventos.DescartarEvento.DTOs;
using Norvia.Application.Features.Eventos.RegistrarInvestigacion;
using Norvia.Application.Features.Eventos.RegistrarInvestigacion.DTOs;

namespace Norvia.API.Controllers;

/// <summary>Módulo Eventos / Accidentes (M6).</summary>
[ApiController]
[Route("api/eventos")]
public sealed class EventosController : ControllerBase
{
    /// <summary>
    /// HU-047 / Fase 2: reporta un evento con evidencias opcionales (multipart/form-data).
    /// Los archivos aceptan 0..N ficheros; tipo de cada uno indicado con codigoTipoArchivo[i].
    /// Si algún archivo es inválido, no se crea nada. SubidoPorId = null (anonimato, D11, RN-26).
    /// </summary>
    [HttpPost]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(ReportarEventoResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Reportar(
        [FromForm] ReportarEventoRequestDto request,
        [FromForm] IFormFileCollection? archivos,
        [FromForm] string[]? codigosTipoArchivo,
        [FromServices] ReportarEventoServicio servicio,
        CancellationToken cancellationToken)
    {
        // Construye los comandos de archivo desde el multipart.
        var comandos = new List<SubirArchivoComando>();
        if (archivos is not null && archivos.Count > 0)
        {
            var codigos = codigosTipoArchivo ?? [];
            for (int i = 0; i < archivos.Count; i++)
            {
                var archivo = archivos[i];
                var codigo = i < codigos.Length ? codigos[i] : string.Empty;
                var stream = new MemoryStream();
                await archivo.CopyToAsync(stream, cancellationToken);
                stream.Seek(0, SeekOrigin.Begin);
                comandos.Add(new SubirArchivoComando(stream, archivo.FileName, archivo.ContentType, archivo.Length, codigo));
            }
        }
        return (await servicio.EjecutarAsync(request, comandos, cancellationToken)).AHttpCreado(this);
    }

    /// <summary>HU-047: listado resumido de eventos de la empresa, con filtros opcionales en snake_case (?estado=&amp;tipo=&amp;esGrave=).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<EventoResumenResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Listar(
        [FromQuery] string? estado, [FromQuery] string? tipo, [FromQuery] bool? esGrave,
        [FromServices] ListarEventosServicio servicio, CancellationToken cancellationToken) =>
        (await servicio.EjecutarAsync(estado, tipo, esGrave, cancellationToken)).AHttp(this);

    /// <summary>HU-052: cuántos eventos hubo en el periodo, por tipo, gravedad y mes; sin descartados ni datos de personas.</summary>
    [HttpGet("estadisticas")]
    [ProducesResponseType(typeof(EstadisticasEventosResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Estadisticas(
        [FromQuery] FiltrosEstadisticasDto filtros, [FromServices] ObtenerEstadisticasServicio servicio, CancellationToken cancellationToken) =>
        (await servicio.EjecutarAsync(filtros, cancellationToken)).AHttp(this);

    /// <summary>HU-047: detalle completo de un evento reportado en la empresa.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(EventoDetalleResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Obtener(
        Guid id, [FromServices] ObtenerEventoServicio servicio, CancellationToken cancellationToken) =>
        (await servicio.EjecutarAsync(id, cancellationToken)).AHttp(this);

    /// <summary>HU-049: registra o corrige la investigación (causas, conclusiones, quién y cuándo); el evento queda en investigación.</summary>
    [HttpPut("{id:guid}/investigacion")]
    [ProducesResponseType(typeof(EventoDetalleResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Investigar(
        Guid id, RegistrarInvestigacionRequestDto request, [FromServices] RegistrarInvestigacionServicio servicio, CancellationToken cancellationToken) =>
        (await servicio.EjecutarAsync(id, request, cancellationToken)).AHttp(this);

    /// <summary>HU-049: cierra el evento; exige investigación y al menos una medida correctiva (RN-28).</summary>
    [HttpPost("{id:guid}/cierre")]
    [ProducesResponseType(typeof(EventoDetalleResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Cerrar(Guid id, [FromServices] CerrarEventoServicio servicio, CancellationToken cancellationToken) =>
        (await servicio.EjecutarAsync(id, cancellationToken)).AHttp(this);

    /// <summary>HU-049: descarta un reporte falso, duplicado o inválido, con motivo opcional (RN-28).</summary>
    [HttpPatch("{id:guid}/descarte")]
    [ProducesResponseType(typeof(EventoDetalleResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Descartar(
        Guid id, DescartarEventoRequestDto request, [FromServices] DescartarEventoServicio servicio, CancellationToken cancellationToken) =>
        (await servicio.EjecutarAsync(id, request, cancellationToken)).AHttp(this);

    /// <summary>HU-050: las medidas correctivas del evento (tareas del plan con origen en él) con su avance.</summary>
    [HttpGet("{id:guid}/medidas-correctivas")]
    [ProducesResponseType(typeof(IReadOnlyList<MedidaCorrectivaResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ListarMedidas(
        Guid id, [FromServices] ListarMedidasCorrectivasServicio servicio, CancellationToken cancellationToken) =>
        (await servicio.EjecutarAsync(id, cancellationToken)).AHttp(this);

    /// <summary>HU-050: agrega una medida correctiva, que queda como tarea del plan con origen en el evento (RN-23).</summary>
    [HttpPost("{id:guid}/medidas-correctivas")]
    [ProducesResponseType(typeof(MedidaCorrectivaResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CrearMedida(
        Guid id, CrearMedidaCorrectivaRequestDto request, [FromServices] CrearMedidaCorrectivaServicio servicio, CancellationToken cancellationToken) =>
        (await servicio.EjecutarAsync(id, request, cancellationToken)).AHttpCreado(this);

    /// <summary>HU-100 / Fase 2: evidencias adjuntas al evento. Solo admin y responsable_sst. PuedeSubir siempre es false.</summary>
    [HttpGet("{id:guid}/evidencias")]
    [ProducesResponseType(typeof(ListaArchivosResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ListarEvidencias(
        Guid id, [FromServices] ListarArchivosEventoServicio servicio, CancellationToken cancellationToken) =>
        (await servicio.EjecutarAsync(id, cancellationToken)).AHttp(this);

    /// <summary>HU-051: los riesgos que el evento reveló y los que se reevaluaron a raíz de él, con el nivel de antes y después.</summary>
    [HttpGet("{id:guid}/riesgos")]
    [ProducesResponseType(typeof(IReadOnlyList<RiesgoDelEventoResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ListarRiesgos(
        Guid id, [FromServices] ListarRiesgosDelEventoServicio servicio, CancellationToken cancellationToken) =>
        (await servicio.EjecutarAsync(id, cancellationToken)).AHttp(this);
}
