using Norvia.Application.Common.Almacenamiento;
using Norvia.Application.Common.CasosDeUso;
using Norvia.Application.Common.Interfaces;
using Norvia.Application.Common.Resultados;
using Norvia.Application.Features.Archivos.Common;
using Norvia.Application.Features.Archivos.Common.DTOs;
using Norvia.Domain.Entities.Archivos;
using Norvia.Domain.Enums;

namespace Norvia.Application.Features.Archivos.SubirArchivoEvento;

/// <summary>
/// HU-100: adjunta evidencia a un evento ya reportado. Solo admin_empresa y responsable_sst
/// pueden agregar evidencia después del reporte inicial (anonimato protegido por diseño).
/// SubidoPorId = vinculoId del autenticado; la evidencia del reporte inicial (anónima) se guarda
/// en ReportarEvento y queda con SubidoPorId = null.
/// </summary>
public sealed class SubirArchivoEventoServicio(
    ArchivoValidator validador,
    ISubirArchivoEventoRepositorio repo,
    IAlmacenamientoArchivos almacenamiento,
    IUnidadDeTrabajo udt,
    ITenantActual sesion) : IServicioCasoDeUso
{
    public async Task<Resultado<ArchivoResponseDto>> EjecutarAsync(
        Guid accidenteId, SubirArchivoComando cmd, CancellationToken ct)
    {
        if (sesion.VinculoEmpresaId is not Guid vinculoId ||
            sesion.EmpresaId is not Guid empresaId) return Errores.SinVinculo;

        var validacion = await validador.ValidarAsync(cmd, RecursoArchivo.Accidente, ct);
        if (!validacion.EsExito) return validacion.Error!;
        var tipo = validacion.Valor;

        var accidente = await repo.BuscarAccidenteAsync(accidenteId, ct);
        if (accidente is null) return Errores.RecursoNoEncontrado;

        if (tipo.MaximoPorRecurso == 1)
            await repo.DesactivarArchivosAnterioresAsync(accidenteId, tipo.Id, ct);

        var archivoId = Guid.CreateVersion7();
        var clave = $"empresas/{empresaId}/accidente/{accidenteId}/{archivoId}";
        var subido = await almacenamiento.SubirAsync(clave, cmd.Contenido, cmd.TipoContenido, ct);

        var archivo = new Archivo
        {
            Id = archivoId,
            EmpresaId = empresaId,
            TipoArchivoId = tipo.Id,
            ClaveObjeto = clave,
            NombreOriginal = cmd.NombreOriginal,
            TipoContenido = cmd.TipoContenido,
            TamanoBytes = subido.TamañoBytes,
            HashSha256 = subido.HashSha256,
            SubidoPorId = vinculoId,
            Activo = true,
        };
        var enlace = new ArchivoAccidente { EmpresaId = empresaId, AccidenteId = accidenteId, ArchivoId = archivoId };

        await repo.AgregarAsync(archivo, enlace, ct);
        await udt.GuardarCambiosAsync(ct);

        return new ArchivoResponseDto(
            archivo.Id, archivo.NombreOriginal, archivo.TipoContenido,
            archivo.TamanoBytes, archivo.FechaSubida, tipo.Codigo, archivo.Activo);
    }
}
