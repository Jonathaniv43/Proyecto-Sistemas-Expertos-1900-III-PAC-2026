namespace Norvia.Application.Features.Empresas.DesactivarLogoEmpresa.DTOs;

/// <summary>HU-121: quita un logo. Solo se admite <c>activo = false</c> (sin borrado físico).</summary>
public sealed record DesactivarLogoEmpresaRequestDto
{
    public bool? Activo { get; init; }
}
