namespace Norvia.Domain.Enums;

/// <summary>Tipo de recurso al que puede adjuntarse un archivo (D14).</summary>
public enum RecursoArchivo
{
    Tarea,
    Accidente,
    Documento,
    Vinculo,
    /// <summary>La propia empresa: su logo (D31, HU-121).</summary>
    Empresa,
}
