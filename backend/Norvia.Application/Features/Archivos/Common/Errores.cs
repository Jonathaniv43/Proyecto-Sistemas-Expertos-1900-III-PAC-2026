using Norvia.Application.Common.Resultados;

namespace Norvia.Application.Features.Archivos.Common;

internal static class Errores
{
    internal static readonly Error SinVinculo =
        new("archivo.sin_vinculo", "Se requiere una sesión de empresa.", TipoError.NoAutorizado);

    internal static readonly Error TipoArchivoNoValido =
        new("archivo.tipo_no_valido", "El tipo de archivo no existe o está desactivado.", TipoError.Validacion);

    internal static readonly Error TipoArchivoRecursoInvalido =
        new("archivo.tipo_recurso_invalido", "El tipo de archivo no corresponde a este recurso.", TipoError.Validacion);

    internal static readonly Error MimeNoPermitido =
        new("archivo.mime_no_permitido", "El tipo de contenido del archivo no está permitido para este tipo.", TipoError.Validacion);

    internal static readonly Error ArchivoDemasiadoGrande =
        new("archivo.demasiado_grande", "El archivo supera el tamaño máximo permitido.", TipoError.Validacion);

    internal static readonly Error FirmaArchivoInvalida =
        new("archivo.firma_invalida", "El contenido del archivo no coincide con su tipo declarado.", TipoError.Validacion);

    internal static readonly Error RecursoNoEncontrado =
        new("archivo.recurso_no_encontrado", "El recurso al que se intenta adjuntar el archivo no existe.", TipoError.NoEncontrado);

    internal static readonly Error ArchivoNoEncontrado =
        new("archivo.no_encontrado", "El archivo no existe o ya fue desactivado.", TipoError.NoEncontrado);

    internal static readonly Error AccesoDenegado =
        new("archivo.acceso_denegado", "No tiene permiso para acceder a este archivo.", TipoError.Prohibido);

    internal static readonly Error TareaAjena =
        new("archivo.tarea_ajena", "Solo puede adjuntar archivos a las tareas que tiene asignadas.", TipoError.Prohibido);

    internal static readonly Error VinculoAjeno =
        new("archivo.vinculo_ajeno", "Solo puede adjuntar archivos a su propio vínculo.", TipoError.Prohibido);

    internal static readonly Error DocumentoVigente =
        new("archivo.documento_vigente", "No se puede desactivar un anexo de un documento con versión vigente.", TipoError.Conflicto);

    internal static readonly Error TareaCompletada =
        new("archivo.tarea_completada", "No se puede desactivar un archivo de una tarea ya completada.", TipoError.Conflicto);
}
