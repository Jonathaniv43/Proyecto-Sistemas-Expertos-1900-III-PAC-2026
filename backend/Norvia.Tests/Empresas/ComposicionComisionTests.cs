using Norvia.Application.Features.Empresas;

namespace Norvia.Tests.Empresas;

/// <summary>HU-028 (RN-32): tabla del art. 14, probada en los bordes de cada tramo. No usa la base.</summary>
public sealed class ComposicionComisionTests
{
    [Theory]
    [InlineData(0, false, 0)]
    [InlineData(9, false, 0)]
    [InlineData(10, true, 1)]
    [InlineData(49, true, 1)]
    [InlineData(50, true, 2)]
    [InlineData(99, true, 2)]
    [InlineData(100, true, 3)]
    [InlineData(499, true, 3)]
    [InlineData(500, true, 4)]
    [InlineData(999, true, 4)]
    [InlineData(1000, true, 5)]
    [InlineData(250000, true, 5)]
    public void Calcula_los_representantes_segun_el_tramo(int trabajadores, bool obligatoria, int representantes)
    {
        var comision = ComposicionComision.Calcular(trabajadores);

        Assert.Equal(obligatoria, comision.Obligatoria);
        Assert.Equal(representantes, comision.RepresentantesPorParte);
        Assert.Equal(representantes, comision.SuplentesPorParte); // cada representante lleva su suplente
    }

    [Fact]
    public void Sin_el_numero_de_trabajadores_no_da_resultado()
    {
        var comision = ComposicionComision.Calcular(null);

        Assert.Null(comision.Obligatoria);
        Assert.Null(comision.RepresentantesPorParte);
        Assert.Null(comision.SuplentesPorParte);
    }
}
