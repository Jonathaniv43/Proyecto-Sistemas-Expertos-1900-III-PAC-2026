using Norvia.Application.Common.CasosDeUso;
using Norvia.Application.Common.Interfaces;
using Norvia.Application.Common.Resultados;
using Norvia.Application.Features.Archivos.Common;
using Norvia.Domain.Entities.Acceso;

namespace Norvia.Application.Features.Archivos.DesactivarArchivo;

/// <summary>
/// Desactiva (borrado lógico) un archivo. Admin y responsable_sst pueden desactivar
/// cualquier archivo de su empresa. Colaborador solo el propio en tarea asignada.
/// No se puede desactivar un archivo de tarea completada.
/// </summary>
public sealed class DesactivarArchivoServicio(
    IDesactivarArchivoRepositorio repo,
    IUnidadDeTrabajo uow,
    ITenantActual sesion) : IServicioCasoDeUso
{
    public async Task<Resultado> EjecutarAsync(Guid archivoId, CancellationToken ct)
    {
        if (sesion.VinculoEmpresaId is not Guid vinculoId) return Errores.SinVinculo;

        var archivo = await repo.BuscarArchivoAsync(archivoId, ct);
        if (archivo is null || !archivo.Activo) return Errores.ArchivoNoEncontrado;

        var contexto = await repo.ObtenerContextoAsync(archivoId, ct);
        if (contexto is null) return Errores.ArchivoNoEncontrado;

        var rolId = await repo.RolDelVinculoAsync(vinculoId, ct);
        var error = VerificarAcceso(contexto, rolId, vinculoId);
        if (error is not null) return error;

        archivo.Activo = false;
        await uow.GuardarCambiosAsync(ct);
        return Resultado.Exito();
    }

    private static Error? VerificarAcceso(ContextoArchivo contexto, short rolId, Guid vinculoId) =>
        contexto switch
        {
            ContextoArchivoTarea ctx when ctx.TareaCompletada => Errores.TareaCompletada,

            ContextoArchivoTarea ctx when rolId is Rol.ColaboradorId &&
                ctx.ResponsableId != vinculoId => Errores.TareaAjena,

            ContextoArchivoEvento _ when rolId is Rol.ColaboradorId or Rol.EncuestadoId =>
                Errores.AccesoDenegado,

            ContextoArchivoDocumento ctx when rolId is Rol.ColaboradorId or Rol.EncuestadoId &&
                ctx.EstaVigente => Errores.DocumentoVigente,

            ContextoArchivoVinculo ctx when rolId is Rol.ColaboradorId or Rol.EncuestadoId &&
                ctx.VinculoEmpresaId != vinculoId => Errores.VinculoAjeno,

            _ when rolId is Rol.EncuestadoId => Errores.AccesoDenegado,

            _ => null
        };
}
