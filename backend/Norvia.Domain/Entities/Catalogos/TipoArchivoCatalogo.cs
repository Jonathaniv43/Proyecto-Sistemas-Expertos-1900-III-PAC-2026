using Norvia.Domain.Enums;

namespace Norvia.Domain.Entities.Catalogos;

/// <summary>
/// Catálogo global de tipos de archivo permitidos (D14). Define los formatos MIME, el tamaño máximo
/// y el máximo de archivos por recurso para cada tipo. Semilla en <c>TiposArchivoSeeder</c>.
/// </summary>
public class TipoArchivoCatalogo
{
    public const string CodigoEvidenciaTarea = "evidencia_tarea";
    public const string CodigoEvidenciaEvento = "evidencia_evento";
    public const string CodigoAnexoDocumento = "anexo_documento";
    public const string CodigoDocumentoIdentidad = "documento_identidad";
    public const string CodigoFotografia = "fotografia";
    public const string CodigoLogoClaro = "logo_claro";
    public const string CodigoLogoOscuro = "logo_oscuro";

    public Guid Id { get; set; } = Guid.CreateVersion7();
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public RecursoArchivo Recurso { get; set; }

    /// <summary>Lista blanca de tipos MIME aceptados (p. ej. "application/pdf", "image/jpeg").</summary>
    public string[] TiposContenido { get; set; } = [];
    public int TamanoMaximoMb { get; set; }

    /// <summary>Máximo de archivos activos del tipo por recurso. Nulo = sin límite.</summary>
    public int? MaximoPorRecurso { get; set; }
    public bool Activo { get; set; } = true;
}
