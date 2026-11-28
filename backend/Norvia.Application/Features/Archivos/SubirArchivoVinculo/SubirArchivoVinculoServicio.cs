using Norvia.Application.Common.Almacenamiento;
using Norvia.Application.Common.CasosDeUso;
using Norvia.Application.Common.Interfaces;
using Norvia.Application.Common.Resultados;
using Norvia.Application.Features.Archivos.Common;
using Norvia.Application.Features.Archivos.Common.DTOs;
using Norvia.Domain.Entities.Acceso;
using Norvia.Domain.Entities.Archivos;
using Norvia.Domain.Enums;

namespace Norvia.Application.Features.Archivos.SubirArchivoVinculo;

/// <summary>
/// Adjunta fotografía o documento de identidad a un vínculo de empresa.
/// Admin y responsable_sst: cualquier vínculo. Colaborador y encuestado: solo el suyo.
/// Con MaximoPorRecurso = 1 el anterior se desactiva (queda en historial).
/// </summary>
public sealed class SubirArchivoVinculoServicio(
    ArchivoValidator validador,
    ISubirArchivoVinculoRepositorio repo,
    IAlmacenamientoArchivos almacenamiento,
    IUnidadDeTrabajo udt,
    ITenantActual sesion) : IServicioCasoDeUso
{
    public async Task<Resultado<ArchivoResponseDto>> EjecutarAsync(
        Guid vinculoEmpresaId, SubirArchivoComando cmd, CancellationToken ct)
    {
        if (sesion.VinculoEmpresaId is not Guid sesionVinculoId ||
            sesion.EmpresaId is not Guid empresaId) return Errores.SinVinculo;

        var validacion = await validador.ValidarAsync(cmd, RecursoArchivo.Vinculo, ct);
        if (!validacion.EsExito) return validacion.Error!;
        var tipo = validacion.Valor;

        var vinculo = await repo.BuscarVinculoAsync(vinculoEmpresaId, ct);
        if (vinculo is null) return Errores.RecursoNoEncontrado;

        var rolId = await repo.RolDelVinculoAsync(sesionVinculoId, ct);
        if (rolId == Rol.ColaboradorId || rolId == Rol.EncuestadoId)
        {
            if (sesionVinculoId != vinculoEmpresaId) return Errores.VinculoAjeno;
        }

        // Si MaximoPorRecurso = 1 (documento_identidad, fotografía), el anterior queda como historial.
        if (tipo.MaximoPorRecurso == 1)
            await repo.DesactivarArchivosAnterioresAsync(vinculoEmpresaId, tipo.Id, ct);

        var archivoId = Guid.CreateVersion7();
        var clave = $"empresas/{empresaId}/vinculo/{vinculoEmpresaId}/{archivoId}";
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
            SubidoPorId = sesionVinculoId,
            Activo = true,
        };
        var enlace = new ArchivoVinculo
        {
            EmpresaId = empresaId,
            VinculoEmpresaId = vinculoEmpresaId,
            ArchivoId = archivoId,
        };

        await repo.AgregarAsync(archivo, enlace, ct);
        await udt.GuardarCambiosAsync(ct);

        return new ArchivoResponseDto(
            archivo.Id, archivo.NombreOriginal, archivo.TipoContenido,
            archivo.TamanoBytes, archivo.FechaSubida, tipo.Codigo, archivo.Activo);
    }
}
