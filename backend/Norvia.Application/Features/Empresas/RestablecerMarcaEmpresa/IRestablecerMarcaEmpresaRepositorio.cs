using Norvia.Domain.Entities.Archivos;
using Norvia.Domain.Entities.Empresas;

namespace Norvia.Application.Features.Empresas.RestablecerMarcaEmpresa;

public interface IRestablecerMarcaEmpresaRepositorio
{
    /// <summary>Empresa de la sesión, con seguimiento.</summary>
    Task<Empresa?> BuscarAsync(Guid empresaId, CancellationToken ct);

    /// <summary>Todos los logos activos de la empresa (claro y oscuro), con seguimiento para desactivarlos.</summary>
    Task<IReadOnlyList<Archivo>> LogosActivosAsync(CancellationToken ct);
}
