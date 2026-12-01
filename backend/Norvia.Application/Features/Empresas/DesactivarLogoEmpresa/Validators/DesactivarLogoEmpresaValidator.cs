using FluentValidation;
using Norvia.Application.Features.Empresas.DesactivarLogoEmpresa.DTOs;

namespace Norvia.Application.Features.Empresas.DesactivarLogoEmpresa.Validators;

public sealed class DesactivarLogoEmpresaValidator : AbstractValidator<DesactivarLogoEmpresaRequestDto>
{
    public DesactivarLogoEmpresaValidator()
    {
        RuleFor(x => x.Activo)
            .NotNull().WithMessage("Indica activo = false para quitar el logo.")
            .Equal(false).WithMessage("Un logo quitado no se vuelve a activar: sube uno nuevo.");
    }
}
