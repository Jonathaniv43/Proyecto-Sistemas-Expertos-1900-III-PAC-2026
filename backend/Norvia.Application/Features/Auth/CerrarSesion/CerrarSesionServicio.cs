using Norvia.Application.Common.CasosDeUso;
using Norvia.Application.Common.Interfaces;
using Norvia.Application.Common.Resultados;

namespace Norvia.Application.Features.Auth.CerrarSesion;

/// <summary>Cierra la sesión borrando su refresh (RN-66). Es idempotente: sin cookie o token desconocido también da éxito.</summary>
public sealed class CerrarSesionServicio(
    ICerrarSesionRepositorio repo,
    IUnidadDeTrabajo uow,
    ITokenServicio tokens) : IServicioCasoDeUso
{
    public async Task<Resultado> EjecutarAsync(string? refreshPlano, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(refreshPlano))
            return Resultado.Exito();

        var fila = await repo.BuscarRefreshAsync(tokens.HashRefresh(refreshPlano), cancellationToken);
        if (fila is not null)
        {
            repo.EliminarRefresh(fila);
            await uow.GuardarCambiosAsync(cancellationToken);
        }

        return Resultado.Exito();
    }
}
