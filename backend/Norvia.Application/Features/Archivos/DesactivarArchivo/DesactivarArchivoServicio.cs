using Norvia.Application.Common.CasosDeUso;
using Norvia.Application.Common.Interfaces;
using Norvia.Application.Common.Resultados;
using Norvia.Application.Features.Archivos.Common;

namespace Norvia.Application.Features.Archivos.DesactivarArchivo;

/// <summary>
/// Desactiva (borrado lógico) un archivo según la matriz de permisos del plan (D14, Fase 2).
/// Solo SST puede desactivar evidencias de evento; colaborador solo lo que él subió en tarea asignada.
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
        var error = ReglaDesactivarArchivo.VerificarAcceso(contexto, rolId, vinculoId);
        if (error is not null) return error;

        archivo.Activo = false;
        await uow.GuardarCambiosAsync(ct);
        return Resultado.Exito();
    }
}
