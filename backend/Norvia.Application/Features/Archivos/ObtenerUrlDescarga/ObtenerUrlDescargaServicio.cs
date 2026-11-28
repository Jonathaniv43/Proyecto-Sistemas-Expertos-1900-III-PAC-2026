using Norvia.Application.Common.Almacenamiento;
using Norvia.Application.Common.CasosDeUso;
using Norvia.Application.Common.Interfaces;
using Norvia.Application.Common.Resultados;
using Norvia.Application.Features.Archivos.Common;
using Norvia.Application.Features.Archivos.ObtenerUrlDescarga.DTOs;
using Norvia.Domain.Entities.Acceso;

namespace Norvia.Application.Features.Archivos.ObtenerUrlDescarga;

/// <summary>
/// Genera una URL prefirmada para descargar un archivo. Aplica las mismas
/// reglas de acceso que ListarArchivos del recurso correspondiente.
/// </summary>
public sealed class ObtenerUrlDescargaServicio(
    IObtenerUrlDescargaRepositorio repo,
    IAlmacenamientoArchivos almacenamiento,
    ITenantActual sesion) : IServicioCasoDeUso
{
    public async Task<Resultado<UrlDescargaResponseDto>> EjecutarAsync(
        Guid archivoId, CancellationToken ct)
    {
        if (sesion.VinculoEmpresaId is not Guid vinculoId) return Errores.SinVinculo;

        var archivo = await repo.BuscarArchivoAsync(archivoId, ct);
        if (archivo is null || !archivo.Activo) return Errores.ArchivoNoEncontrado;

        var contexto = await repo.ObtenerContextoAsync(archivoId, ct);
        if (contexto is null) return Errores.ArchivoNoEncontrado;

        var rolId = await repo.RolDelVinculoAsync(vinculoId, ct);
        var verificacion = VerificarAcceso(contexto, rolId, vinculoId);
        if (verificacion is not null) return verificacion;

        var url = await almacenamiento.GenerarUrlDescargaAsync(
            archivo.ClaveObjeto, archivo.NombreOriginal, archivo.TipoContenido, ct);

        return new UrlDescargaResponseDto(url, archivo.NombreOriginal, archivo.TipoContenido);
    }

    private static Error? VerificarAcceso(ContextoArchivo contexto, short rolId, Guid vinculoId) =>
        contexto switch
        {
            ContextoArchivoTarea ctx when rolId is Rol.ColaboradorId &&
                ctx.ResponsableId != vinculoId => Errores.TareaAjena,

            ContextoArchivoEvento _ when rolId is Rol.ColaboradorId or Rol.EncuestadoId =>
                Errores.AccesoDenegado,

            ContextoArchivoDocumento ctx when rolId is Rol.ColaboradorId or Rol.EncuestadoId &&
                !ctx.EstaVigente => Errores.AccesoDenegado,

            ContextoArchivoVinculo ctx when rolId is Rol.ColaboradorId or Rol.EncuestadoId &&
                ctx.VinculoEmpresaId != vinculoId && !ctx.EsFotografia => Errores.AccesoDenegado,

            _ => null
        };
}
