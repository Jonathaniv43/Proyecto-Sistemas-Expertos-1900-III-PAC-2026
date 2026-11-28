using Norvia.Application.Common.Almacenamiento;
using Norvia.Application.Common.CasosDeUso;
using Norvia.Application.Common.Interfaces;
using Norvia.Application.Common.Resultados;
using Norvia.Application.Features.Archivos.Common;
using Norvia.Application.Features.Eventos.ReportarEvento.DTOs;
using Norvia.Domain.Entities.Accidentes;
using Norvia.Domain.Entities.Archivos;
using Norvia.Domain.Enums;

namespace Norvia.Application.Features.Eventos.ReportarEvento;

/// <summary>
/// HU-047 / Fase 2: registra un evento de forma anónima y adjunta las evidencias enviadas en el mismo multipart.
/// Los archivos se suben al storage y se guardan en la MISMA unidad de trabajo que el evento.
/// SubidoPorId = null para preservar el anonimato (D11, RN-26, RN-27).
/// Si algún archivo es inválido, no se crea nada (todo o nada).
/// </summary>
public sealed class ReportarEventoServicio(
    IReportarEventoRepositorio repositorio,
    ArchivoValidator validadorArchivos,
    IAlmacenamientoArchivos almacenamiento,
    IUnidadDeTrabajo unidadDeTrabajo,
    ITenantActual sesion,
    IReloj reloj) : IServicioCasoDeUso
{
    private static readonly TimeSpan MargenDesfaseReloj = TimeSpan.FromMinutes(5);

    public async Task<Resultado<ReportarEventoResponseDto>> EjecutarAsync(
        ReportarEventoRequestDto request,
        IReadOnlyList<SubirArchivoComando> archivos,
        CancellationToken ct)
    {
        // EmpresaId viene del token (AsignarEmpresaInterceptor); el servicio no lo necesita explícitamente.
        if (sesion.EmpresaId is not Guid empresaId) return Errores.SinEmpresa;

        var ahora = await reloj.AhoraAsync(ct);
        var fechaEventoUtc = NormalizarUtc(request.FechaHoraEvento!.Value);
        if (fechaEventoUtc > ahora.Add(MargenDesfaseReloj))
            return Errores.FechaEventoFutura;

        // Validar todos los archivos ANTES de subir o guardar nada (todo o nada).
        var tiposValidados = new List<Guid>(archivos.Count);
        foreach (var cmd in archivos)
        {
            var validacion = await validadorArchivos.ValidarAsync(cmd, RecursoArchivo.Accidente, ct);
            if (!validacion.EsExito) return validacion.Error!;
            tiposValidados.Add(validacion.Valor!.Id);
        }

        var evento = new Accidente
        {
            Tipo = request.Tipo!.Value,
            EstadoEnfermedad = request.EstadoEnfermedad,
            EsGrave = request.EsGrave,
            FechaHoraEvento = fechaEventoUtc,
            Lugar = string.IsNullOrWhiteSpace(request.Lugar) ? null : request.Lugar.Trim(),
            Descripcion = request.Descripcion.Trim(),
            Estado = EstadoAccidente.Abierto
        };
        repositorio.Agregar(evento);

        // Subir archivos al storage y preparar filas (sin SubidoPorId = anonimato).
        for (int i = 0; i < archivos.Count; i++)
        {
            var cmd = archivos[i];
            var archivoId = Guid.CreateVersion7();
            var clave = $"empresas/{empresaId}/accidente/{evento.Id}/{archivoId}";
            var subido = await almacenamiento.SubirAsync(clave, cmd.Contenido, cmd.TipoContenido, ct);

            var fila = new Archivo
            {
                Id = archivoId,
                EmpresaId = empresaId,
                TipoArchivoId = tiposValidados[i],
                ClaveObjeto = clave,
                NombreOriginal = cmd.NombreOriginal,
                TipoContenido = cmd.TipoContenido,
                TamanoBytes = subido.TamañoBytes,
                HashSha256 = subido.HashSha256,
                SubidoPorId = null,   // Anonimato: D11, RN-26
                Activo = true
            };
            var enlace = new ArchivoAccidente { EmpresaId = empresaId, AccidenteId = evento.Id, ArchivoId = archivoId };

            repositorio.AgregarArchivo(fila);
            repositorio.AgregarEnlace(enlace);
        }

        await unidadDeTrabajo.GuardarCambiosAsync(ct);

        return new ReportarEventoResponseDto(
            evento.Id,
            evento.Tipo,
            evento.Estado,
            evento.EstadoEnfermedad,
            evento.EsGrave,
            evento.FechaHoraEvento,
            evento.RegistradoEn);
    }

    private static DateTime NormalizarUtc(DateTime fecha) => fecha.Kind switch
    {
        DateTimeKind.Utc => fecha,
        DateTimeKind.Local => fecha.ToUniversalTime(),
        _ => DateTime.SpecifyKind(fecha, DateTimeKind.Utc)
    };
}
