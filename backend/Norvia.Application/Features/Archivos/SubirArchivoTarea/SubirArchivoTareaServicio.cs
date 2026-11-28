using Norvia.Application.Common.Almacenamiento;
using Norvia.Application.Common.CasosDeUso;
using Norvia.Application.Common.Interfaces;
using Norvia.Application.Common.Resultados;
using Norvia.Application.Features.Archivos.Common;
using Norvia.Application.Features.Archivos.Common.DTOs;
using Norvia.Domain.Entities.Acceso;
using Norvia.Domain.Entities.Archivos;
using Norvia.Domain.Enums;

namespace Norvia.Application.Features.Archivos.SubirArchivoTarea;

/// <summary>HU-045: adjunta un archivo a una tarea del plan. Colaborador solo en sus tareas asignadas (RN).</summary>
public sealed class SubirArchivoTareaServicio(
    ArchivoValidator validador,
    ISubirArchivoTareaRepositorio repo,
    IAlmacenamientoArchivos almacenamiento,
    IUnidadDeTrabajo udt,
    ITenantActual sesion) : IServicioCasoDeUso
{
    public async Task<Resultado<ArchivoResponseDto>> EjecutarAsync(
        Guid tareaId, SubirArchivoComando cmd, CancellationToken ct)
    {
        if (sesion.VinculoEmpresaId is not Guid vinculoId ||
            sesion.EmpresaId is not Guid empresaId) return Errores.SinVinculo;

        var validacion = await validador.ValidarAsync(cmd, RecursoArchivo.Tarea, ct);
        if (!validacion.EsExito) return validacion.Error!;
        var tipo = validacion.Valor;

        var tarea = await repo.BuscarTareaAsync(tareaId, ct);
        if (tarea is null) return Errores.RecursoNoEncontrado;

        var rolId = await repo.RolDelVinculoAsync(vinculoId, ct);
        if (rolId == Rol.ColaboradorId && tarea.ResponsableId != vinculoId)
            return Errores.TareaAjena;

        if (tipo.MaximoPorRecurso == 1)
            await repo.DesactivarArchivosAnterioresAsync(tareaId, tipo.Id, ct);

        var archivoId = Guid.CreateVersion7();
        var clave = $"empresas/{empresaId}/tarea/{tareaId}/{archivoId}";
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
        var enlace = new ArchivoTarea { EmpresaId = empresaId, TareaId = tareaId, ArchivoId = archivoId };

        await repo.AgregarAsync(archivo, enlace, ct);
        await udt.GuardarCambiosAsync(ct);

        return new ArchivoResponseDto(
            archivo.Id, archivo.NombreOriginal, archivo.TipoContenido,
            archivo.TamanoBytes, archivo.FechaSubida, tipo.Codigo, archivo.Activo);
    }
}
