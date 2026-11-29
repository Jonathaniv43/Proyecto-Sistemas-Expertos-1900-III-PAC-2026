using Norvia.Domain.Entities.Archivos;

namespace Norvia.Application.Features.Empresas.SubirLogoEmpresa;

public interface ISubirLogoEmpresaRepositorio
{
    Task<(bool Existe, string? ColorMarca)> BuscarColorAsync(Guid empresaId, CancellationToken ct);

    /// <summary>Archivos activos de la empresa con ese tipo de logo, con seguimiento para desactivarlos (RN-90).</summary>
    Task<IReadOnlyList<Archivo>> LogosActivosDelTipoAsync(Guid tipoArchivoId, CancellationToken ct);

    Task AgregarAsync(Archivo archivo, ArchivoEmpresa enlace, CancellationToken ct);

    Task<IReadOnlyList<LogoActivo>> LogosActivosAsync(CancellationToken ct);
}
