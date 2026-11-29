namespace Norvia.Application.Features.Empresas.ObtenerMarcaEmpresa;

public interface IObtenerMarcaEmpresaRepositorio
{
    /// <summary>Si la empresa existe y su color de marca (nulo = tema de Norvia).</summary>
    Task<(bool Existe, string? ColorMarca)> BuscarColorAsync(Guid empresaId, CancellationToken ct);

    /// <summary>Logos activos de la empresa de la sesión (filtro global por EmpresaId).</summary>
    Task<IReadOnlyList<LogoActivo>> LogosActivosAsync(CancellationToken ct);
}
