using Norvia.Application.Features.Empresas.DTOs;

namespace Norvia.Application.Features.Empresas;

/// <summary>
/// Composición de la Comisión Mixta de Higiene y Seguridad (HU-028, RN-32): cuántos representantes
/// exige el art. 14 por cada parte (empleador y trabajadores), cada uno con su suplente. Con menos de
/// 10 trabajadores permanentes la empresa no está obligada a tener comisión (art. 12).
/// Se calcula al responder y no se guarda.
/// </summary>
/// <remarks>
/// La web repite esta tabla en <c>features/empresas/comision.ts</c> para actualizar el bloque mientras
/// se escribe (16-arquitectura §9, punto 7). Si cambia aquí, se cambia allá en el mismo PR.
/// </remarks>
public static class ComposicionComision
{
    /// <summary>Tramos del art. 14: desde cuántos trabajadores corresponde cada número de representantes.</summary>
    private static readonly (int Desde, int Representantes)[] Tramos =
    [
        (1000, 5),
        (500, 4),
        (100, 3),
        (50, 2),
        (10, 1),
    ];

    public static ComisionResponseDto Calcular(int? trabajadoresPermanentes)
    {
        if (trabajadoresPermanentes is not int trabajadores)
            return new ComisionResponseDto(null, null, null);

        foreach (var (desde, representantes) in Tramos)
            if (trabajadores >= desde)
                return new ComisionResponseDto(true, representantes, representantes);

        return new ComisionResponseDto(false, 0, 0);
    }
}
