using Norvia.Application.Common.Almacenamiento;
using Norvia.Application.Common.CasosDeUso;
using Norvia.Application.Common.Interfaces;
using Norvia.Application.Common.Resultados;
using Norvia.Application.Features.Archivos.Common;
using Norvia.Application.Features.Archivos.Common.DTOs;
using Norvia.Domain.Entities.Archivos;
using Norvia.Domain.Enums;

namespace Norvia.Application.Features.Archivos.SubirArchivoDocumento;

/// <summary>Adjunta un anexo a un documento (política/procedimiento). Solo admin_empresa y responsable_sst.</summary>
public sealed class SubirArchivoDocumentoServicio(
    ArchivoValidator validador,
    ISubirArchivoDocumentoRepositorio repo,
    IAlmacenamientoArchivos almacenamiento,
    IUnidadDeTrabajo udt,
    ITenantActual sesion) : IServicioCasoDeUso
{
    public async Task<Resultado<ArchivoResponseDto>> EjecutarAsync(
        Guid documentoId, SubirArchivoComando cmd, CancellationToken ct)
    {
        if (sesion.VinculoEmpresaId is not Guid vinculoId ||
            sesion.EmpresaId is not Guid empresaId) return Errores.SinVinculo;

        var validacion = await validador.ValidarAsync(cmd, RecursoArchivo.Documento, ct);
        if (!validacion.EsExito) return validacion.Error!;
        var tipo = validacion.Valor;

        var documento = await repo.BuscarDocumentoAsync(documentoId, ct);
        if (documento is null) return Errores.RecursoNoEncontrado;

        if (tipo.MaximoPorRecurso == 1)
            await repo.DesactivarArchivosAnterioresAsync(documentoId, tipo.Id, ct);

        var archivoId = Guid.CreateVersion7();
        var clave = $"empresas/{empresaId}/documento/{documentoId}/{archivoId}";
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
        var enlace = new ArchivoDocumento { EmpresaId = empresaId, DocumentoId = documentoId, ArchivoId = archivoId };

        await repo.AgregarAsync(archivo, enlace, ct);
        await udt.GuardarCambiosAsync(ct);

        return new ArchivoResponseDto(
            archivo.Id, archivo.NombreOriginal, archivo.TipoContenido,
            archivo.TamanoBytes, archivo.FechaSubida, tipo.Codigo, archivo.Activo);
    }
}
