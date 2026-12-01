using Norvia.Application.Common.Almacenamiento;
using Norvia.Application.Features.Empresas.DTOs;
using Norvia.Domain.Entities.Catalogos;

namespace Norvia.Application.Features.Empresas;

/// <summary>Logo activo de la empresa tal como lo lee cada repositorio de la marca (HU-121).</summary>
public sealed record LogoActivo(
    string CodigoTipo,
    Guid ArchivoId,
    string ClaveObjeto,
    string NombreOriginal,
    string TipoContenido,
    long TamanoBytes);

/// <summary>
/// Arma la respuesta de la marca (HU-121) para los cinco casos de uso: el color y, por cada logo activo, una URL
/// prefirmada. Lo comparten los slices de la marca, como <c>ArchivoValidator</c> en los de archivos.
/// </summary>
public sealed class ArmadorMarcaEmpresa(IAlmacenamientoArchivos almacenamiento)
{
    /// <summary>Los dos tipos de archivo de la marca (D31).</summary>
    public static readonly IReadOnlyList<string> TiposLogo =
        [TipoArchivoCatalogo.CodigoLogoClaro, TipoArchivoCatalogo.CodigoLogoOscuro];

    public static bool EsTipoLogo(string? codigo) => codigo is not null && TiposLogo.Contains(codigo);

    public async Task<MarcaEmpresaResponseDto> ArmarAsync(
        string? colorMarca, IReadOnlyList<LogoActivo> logos, CancellationToken ct)
    {
        async Task<LogoEmpresaResponseDto?> Logo(string codigo)
        {
            var logo = logos.FirstOrDefault(l => l.CodigoTipo == codigo);
            if (logo is null) return null;
            var url = await almacenamiento.GenerarUrlDescargaAsync(
                logo.ClaveObjeto, logo.NombreOriginal, logo.TipoContenido, ct);
            return new LogoEmpresaResponseDto(logo.ArchivoId, url, logo.NombreOriginal, logo.TamanoBytes);
        }

        return new MarcaEmpresaResponseDto(
            colorMarca,
            await Logo(TipoArchivoCatalogo.CodigoLogoClaro),
            await Logo(TipoArchivoCatalogo.CodigoLogoOscuro));
    }
}
