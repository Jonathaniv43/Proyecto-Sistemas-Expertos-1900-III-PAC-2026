using Norvia.Domain.Entities.Plan;

namespace Norvia.Domain.Entities.Archivos;

/// <summary>Enlace entre <see cref="Archivo"/> y <see cref="Tarea"/> (D14).</summary>
public class ArchivoTarea : ITieneEmpresa
{
    public Guid EmpresaId { get; set; }
    public Guid TareaId { get; set; }
    public Guid ArchivoId { get; set; }

    public Tarea Tarea { get; set; } = null!;
    public Archivo Archivo { get; set; } = null!;
}
