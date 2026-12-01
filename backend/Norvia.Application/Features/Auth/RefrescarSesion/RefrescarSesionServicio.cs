using Norvia.Application.Common.CasosDeUso;
using Norvia.Application.Common.Interfaces;
using Norvia.Application.Common.Resultados;
using Norvia.Application.Common.Seguridad;
using Norvia.Domain.Entities.Acceso;
using Norvia.Domain.Enums;

using Norvia.Application.Features.Auth.DTOs;

namespace Norvia.Application.Features.Auth.RefrescarSesion;

/// <summary>
/// Rota el refresh token (RN-66): borra la fila usada y, si la sesión sigue siendo válida,
/// crea la nueva en la misma transacción. El valor opaco llega desde la cookie HttpOnly.
/// </summary>
public sealed class RefrescarSesionServicio(
    IRefrescarSesionRepositorio repo,
    IUnidadDeTrabajo uow,
    ITokenServicio tokens,
    IReloj reloj,
    EmisorSesion emisor) : IServicioCasoDeUso
{
    public async Task<Resultado<SesionEmitidaDto>> EjecutarAsync(string refreshPlano, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(refreshPlano))
            return Errores.SesionInvalida;

        var fila = await repo.BuscarRefreshAsync(tokens.HashRefresh(refreshPlano), cancellationToken);
        if (fila is null)
            return Errores.SesionInvalida;

        // Un refresh se usa una sola vez, sea válido o no.
        repo.EliminarRefresh(fila);

        var ahora = await reloj.AhoraAsync(cancellationToken);
        var sesion = fila.ExpiraEn > ahora && fila.Acceso.Verificado ? ResolverSesion(fila) : null;
        // Una cuenta desactivada (Usuario.Activo = false) pierde la sesión de empresa al renovar.
        if (sesion is { Tipo: TipoSesion.Empresa }
            && !await repo.UsuarioActivoAsync(fila.VinculoEmpresa!.PersonaId, cancellationToken))
            sesion = null;
        if (sesion is null)
        {
            await uow.GuardarCambiosAsync(cancellationToken);
            return Errores.SesionInvalida;
        }

        var (nueva, emitida) = emisor.Emitir(sesion, ahora);
        repo.AgregarRefresh(nueva);
        await uow.GuardarCambiosAsync(cancellationToken);   // borrar + crear: una sola transacción
        return emitida;
    }

    private static SesionToken? ResolverSesion(RefreshToken fila)
    {
        if (fila.TipoSesion == TipoSesion.Empresa)
        {
            var v = fila.VinculoEmpresa;
            return v is not null && v.Estado == EstadoVinculo.Activo && v.Empresa.Estado == EstadoEmpresa.Activa
                ? new SesionToken(fila.AccesoId, TipoSesion.Empresa, v.Id, v.EmpresaId, v.Rol.Codigo, fila.Acceso.Email, fila.Acceso.PasswordHash is not null)
                : null;
        }

        var staff = fila.Acceso.Staff;
        return staff is not null && staff.Activo
            ? new SesionToken(fila.AccesoId, TipoSesion.Plataforma, null, null, staff.RolStaffPlataforma.Codigo, fila.Acceso.Email, fila.Acceso.PasswordHash is not null)
            : null;
    }
}
