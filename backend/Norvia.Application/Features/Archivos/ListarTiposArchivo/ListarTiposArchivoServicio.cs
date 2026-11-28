using Norvia.Application.Common.CasosDeUso;
using Norvia.Application.Common.Resultados;
using Norvia.Application.Features.Archivos.Common.DTOs;
using Norvia.Domain.Enums;

namespace Norvia.Application.Features.Archivos.ListarTiposArchivo;

/// <summary>
/// GET api/tipos-archivo?recurso=: devuelve los tipos activos del catálogo para un recurso.
/// Lo usan los formularios de reporte de evento (antes de reportar) y cualquier interfaz de subida.
/// </summary>
public sealed class ListarTiposArchivoServicio(IListarTiposArchivoRepositorio repo) : IServicioCasoDeUso
{
    public async Task<Resultado<IReadOnlyList<TipoPermitidoDto>>> EjecutarAsync(
        RecursoArchivo recurso, CancellationToken ct) =>
        Resultado<IReadOnlyList<TipoPermitidoDto>>.Exito(
            await repo.ListarActivosPorRecursoAsync(recurso, ct));
}
