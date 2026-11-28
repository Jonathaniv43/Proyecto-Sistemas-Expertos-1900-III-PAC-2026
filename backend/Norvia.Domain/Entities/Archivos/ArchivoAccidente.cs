using Norvia.Domain.Entities.Accidentes;

namespace Norvia.Domain.Entities.Archivos;

/// <summary>Enlace entre <see cref="Archivo"/> y <see cref="Accidente"/> (D14, D11).</summary>
public class ArchivoAccidente : ITieneEmpresa
{
    public Guid EmpresaId { get; set; }
    public Guid AccidenteId { get; set; }
    public Guid ArchivoId { get; set; }

    public Accidente Accidente { get; set; } = null!;
    public Archivo Archivo { get; set; } = null!;
}
