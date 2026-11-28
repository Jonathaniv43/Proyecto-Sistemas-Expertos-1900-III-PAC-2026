using Norvia.Domain.Entities.Documentos;

namespace Norvia.Domain.Entities.Archivos;

/// <summary>Enlace entre <see cref="Archivo"/> y <see cref="Documento"/> (D14).</summary>
public class ArchivoDocumento : ITieneEmpresa
{
    public Guid EmpresaId { get; set; }
    public Guid DocumentoId { get; set; }
    public Guid ArchivoId { get; set; }

    public Documento Documento { get; set; } = null!;
    public Archivo Archivo { get; set; } = null!;
}
