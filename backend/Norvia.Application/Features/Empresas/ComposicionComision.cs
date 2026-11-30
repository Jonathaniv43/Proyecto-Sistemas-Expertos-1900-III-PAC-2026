using Norvia.Application.Features.Empresas.DTOs;
using Norvia.Domain.Entities.Empresas;

namespace Norvia.Application.Features.Empresas;

/// <summary>
/// Composición de la Comisión Mixta de Higiene y Seguridad (HU-028, RN-32): cuántos representantes
/// exige el art. 14 por cada parte (empleador y trabajadores), cada uno con su suplente. Con menos de
/// 10 trabajadores permanentes la empresa no está obligada a tener comisión (art. 12).
/// Se calcula al responder y no se guarda. La tabla de tramos está en <see cref="Empresa.RepresentantesComision"/>,
/// que también usa el panel (HU-089).
/// </summary>
public static class ComposicionComision
{
    public static ComisionResponseDto Calcular(int? trabajadoresPermanentes)
    {
        if (trabajadoresPermanentes is not int trabajadores)
            return new ComisionResponseDto(null, null, null);

        var representantes = Empresa.RepresentantesComision(trabajadores);
        return new ComisionResponseDto(representantes > 0, representantes, representantes);
    }
}
