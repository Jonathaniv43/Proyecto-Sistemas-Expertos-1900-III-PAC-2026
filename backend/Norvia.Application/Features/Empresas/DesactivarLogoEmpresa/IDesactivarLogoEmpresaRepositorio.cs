using Norvia.Domain.Entities.Archivos;

namespace Norvia.Application.Features.Empresas.DesactivarLogoEmpresa;

public interface IDesactivarLogoEmpresaRepositorio
{
    Task<(bool Existe, string? ColorMarca)> BuscarColorAsync(Guid empresaId, CancellationToken ct);

    /// <summary>Archivos activos de la empresa con ese código de logo, con seguimiento para desactivarlos.</summary>
    Task<IReadOnlyList<Archivo>> LogosActivosDelTipoAsync(string codigoTipo, CancellationToken ct);

    Task<IReadOnlyList<LogoActivo>> LogosActivosAsync(CancellationToken ct);
}
