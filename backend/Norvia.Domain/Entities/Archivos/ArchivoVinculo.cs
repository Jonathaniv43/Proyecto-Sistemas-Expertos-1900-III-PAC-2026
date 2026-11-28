using Norvia.Domain.Entities.Acceso;

namespace Norvia.Domain.Entities.Archivos;

/// <summary>
/// Enlace entre <see cref="Archivo"/> y <see cref="VinculoEmpresa"/> (D14).
/// Apunta a <c>VinculoEmpresa</c> (no a <c>Persona</c>) para mantener el aislamiento multiempresa (D15).
/// </summary>
public class ArchivoVinculo : ITieneEmpresa
{
    public Guid EmpresaId { get; set; }
    public Guid VinculoEmpresaId { get; set; }
    public Guid ArchivoId { get; set; }

    public VinculoEmpresa VinculoEmpresa { get; set; } = null!;
    public Archivo Archivo { get; set; } = null!;
}
