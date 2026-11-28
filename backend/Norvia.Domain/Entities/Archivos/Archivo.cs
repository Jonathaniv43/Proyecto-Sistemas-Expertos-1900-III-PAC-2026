using Norvia.Domain.Entities.Acceso;
using Norvia.Domain.Entities.Catalogos;

namespace Norvia.Domain.Entities.Archivos;

/// <summary>
/// Metadatos de un archivo subido al almacenamiento externo (D14). La clave del objeto en el bucket vive en
/// <see cref="ClaveObjeto"/>; el contenido no pasa por la base. Sin borrado físico: se desactiva con
/// <see cref="Activo"/> = false.
/// </summary>
public class Archivo : ITieneEmpresa
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid EmpresaId { get; set; }
    public Guid TipoArchivoId { get; set; }

    /// <summary>Ruta del objeto en el bucket: <c>empresas/{empresaId}/{recurso}/{recursoId}/{archivoId}</c>.</summary>
    public string ClaveObjeto { get; set; } = string.Empty;
    public string NombreOriginal { get; set; } = string.Empty;
    public string TipoContenido { get; set; } = string.Empty;
    public long TamanoBytes { get; set; }
    public string HashSha256 { get; set; } = string.Empty;

    /// <summary>Nulo solo cuando el archivo es evidencia de un evento anónimo (D11).</summary>
    public Guid? SubidoPorId { get; set; }
    public DateTime FechaSubida { get; set; }
    public bool Activo { get; set; } = true;

    public TipoArchivoCatalogo TipoArchivo { get; set; } = null!;
    public VinculoEmpresa? SubidoPor { get; set; }
}
