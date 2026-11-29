using System.Globalization;
using FluentValidation;
using Norvia.Application.Features.Panel.ObtenerVencimientosMes.DTOs;

namespace Norvia.Application.Features.Panel.ObtenerVencimientosMes.Validators;

public sealed class FiltroVencimientosValidator : AbstractValidator<FiltroVencimientosDto>
{
    public FiltroVencimientosValidator()
    {
        RuleFor(x => x.Mes)
            .Must(m => DateTime.TryParseExact(m, FiltroVencimientosDto.FormatoMes, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out _))
            .When(x => x.Mes is not null)
            .WithMessage("El mes debe tener el formato aaaa-mm, por ejemplo 2026-11.");
    }
}
