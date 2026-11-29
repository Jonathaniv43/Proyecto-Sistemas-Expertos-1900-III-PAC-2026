namespace Norvia.Domain.Entities.Empresas;

/// <summary>Tabla raíz del tenant. No implementa ITieneEmpresa: es la empresa.</summary>
public class Empresa
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public string RazonSocial { get; set; } = string.Empty;
    public string RTN { get; set; } = string.Empty;
    public string? Direccion { get; set; }
    public string? ActividadEconomica { get; set; }
    public short? RubroId { get; set; }
    public int? TrabajadoresPermanentes { get; set; }
    public DateOnly? FechaInicioOperaciones { get; set; }
    public EstadoEmpresa Estado { get; set; } = EstadoEmpresa.Activa;
    public DateTime CreadaEn { get; set; }

    /// <summary>
    /// D31, HU-121: color de marca en <c>#RRGGBB</c> (mayúsculas); nulo = tema de Norvia. Solo se guarda este color:
    /// la escala de tonos la calcula la web (3FN).
    /// </summary>
    public string? ColorMarca { get; set; }

    /// <summary>
    /// RN-32 (art. 12 y 14 del reglamento): representantes que exige la Comisión Mixta por cada parte. Con menos de 10
    /// trabajadores permanentes es 0: la empresa no está obligada a tener comisión. Se calcula y no se guarda.
    /// </summary>
    /// <remarks>
    /// Lo usan el perfil (HU-028) y el panel (HU-089). La web repite esta tabla en
    /// <c>features/empresas/comision.ts</c>; si cambia aquí, se cambia allá en el mismo PR.
    /// </remarks>
    public static int RepresentantesComision(int trabajadoresPermanentes) => trabajadoresPermanentes switch
    {
        >= 1000 => 5,
        >= 500 => 4,
        >= 100 => 3,
        >= 50 => 2,
        >= 10 => 1,
        _ => 0
    };

    /// <summary>Si la empresa está obligada a tener comisión (RN-32); <c>null</c> si falta el número de trabajadores.</summary>
    public static bool? ComisionObligatoria(int? trabajadoresPermanentes) =>
        trabajadoresPermanentes is int t ? RepresentantesComision(t) > 0 : null;

    public Rubro? Rubro { get; set; }
    public ICollection<VinculoEmpresa> Vinculos { get; set; } = new List<VinculoEmpresa>();
    public ICollection<HistorialEstadoEmpresa> HistorialEstados { get; set; } = new List<HistorialEstadoEmpresa>();
}
