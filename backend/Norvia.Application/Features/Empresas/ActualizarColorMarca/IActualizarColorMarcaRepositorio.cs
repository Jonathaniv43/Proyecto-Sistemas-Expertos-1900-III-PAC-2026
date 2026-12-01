using Norvia.Domain.Entities.Empresas;

namespace Norvia.Application.Features.Empresas.ActualizarColorMarca;

public interface IActualizarColorMarcaRepositorio
{
    /// <summary>Empresa de la sesión, con seguimiento para modificarla.</summary>
    Task<Empresa?> BuscarAsync(Guid empresaId, CancellationToken ct);

    Task<IReadOnlyList<LogoActivo>> LogosActivosAsync(CancellationToken ct);
}
