using FluentValidation;
using Norvia.Application.Features.Empresas.ActualizarColorMarca.DTOs;

namespace Norvia.Application.Features.Empresas.ActualizarColorMarca.Validators;

/// <summary>
/// RN-98: solo se valida el formato. Ningún color se rechaza por contraste: la web lo ajusta o advierte al mostrarlo.
/// </summary>
public sealed class ActualizarColorMarcaValidator : AbstractValidator<ActualizarColorMarcaRequestDto>
{
    public ActualizarColorMarcaValidator()
    {
        RuleFor(x => x.ColorMarca)
            .NotEmpty().WithMessage("Elige un color.")
            .Matches("^#[0-9A-Fa-f]{6}$").WithMessage("Escribe un código de 6 caracteres, como #0F766E.");
    }
}
