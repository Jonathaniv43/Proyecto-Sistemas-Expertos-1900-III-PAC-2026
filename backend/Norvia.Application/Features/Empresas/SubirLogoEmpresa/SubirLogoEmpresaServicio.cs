using Norvia.Application.Common.Auditoria;
using Norvia.Application.Common.CasosDeUso;
using Norvia.Application.Common.Interfaces;
using Norvia.Application.Common.Resultados;
using Norvia.Application.Features.Empresas.DTOs;
using Norvia.Application.Common.Almacenamiento;
using Norvia.Application.Features.Archivos.Common;
using Norvia.Domain.Entities.Archivos;
using Norvia.Domain.Enums;

namespace Norvia.Application.Features.Empresas.SubirLogoEmpresa;

/// <summary>
/// HU-121: sube el logo de la empresa para fondo claro u oscuro (D31). Solo admin_empresa (RN-97). Cada tipo admite
/// un solo logo activo: el anterior se desactiva y queda en el historial (RN-90). PNG, JPEG o WebP hasta 1 MB (RN-88).
/// </summary>
public sealed class SubirLogoEmpresaServicio(
    ArchivoValidator validador,
    ISubirLogoEmpresaRepositorio repositorio,
    IAlmacenamientoArchivos almacenamiento,
    ArmadorMarcaEmpresa armador,
    IUnidadDeTrabajo unidadDeTrabajo,
    ITenantActual sesion,
    Auditor auditor) : IServicioCasoDeUso
{
    public async Task<Resultado<MarcaEmpresaResponseDto>> EjecutarAsync(SubirArchivoComando cmd, CancellationToken ct)
    {
        if (sesion.EmpresaId is not Guid empresaId || sesion.VinculoEmpresaId is not Guid vinculoId)
            return Errores.EmpresaNoEncontrada;
        if (!ArmadorMarcaEmpresa.EsTipoLogo(cmd.CodigoTipoArchivo)) return Errores.TipoLogoInvalido;

        var validacion = await validador.ValidarAsync(cmd, RecursoArchivo.Empresa, ct);
        if (!validacion.EsExito) return validacion.Error!;
        var tipo = validacion.Valor;

        var (existe, color) = await repositorio.BuscarColorAsync(empresaId, ct);
        if (!existe) return Errores.EmpresaNoEncontrada;

        // Dentro de la misma unidad de trabajo: si la subida falla, el logo anterior sigue activo.
        foreach (var anterior in await repositorio.LogosActivosDelTipoAsync(tipo.Id, ct))
            anterior.Activo = false;

        var archivoId = Guid.CreateVersion7();
        var clave = $"empresas/{empresaId}/empresa/{empresaId}/{archivoId}"; // RN-89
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
        await repositorio.AgregarAsync(archivo, new ArchivoEmpresa { EmpresaId = empresaId, ArchivoId = archivoId }, ct);

        auditor.Registrar(AccionesAuditoria.EmpresaLogoSubido, EntidadesAuditoria.Empresa, empresaId,
            new { tipo = tipo.Codigo, archivoId, archivo.NombreOriginal });
        await unidadDeTrabajo.GuardarCambiosAsync(ct);

        return await armador.ArmarAsync(color, await repositorio.LogosActivosAsync(ct), ct);
    }
}
