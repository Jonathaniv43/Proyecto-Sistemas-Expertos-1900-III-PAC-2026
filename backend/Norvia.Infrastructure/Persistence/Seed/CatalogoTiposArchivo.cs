using Norvia.Domain.Entities.Catalogos;
using Norvia.Domain.Enums;

namespace Norvia.Infrastructure.Persistence.Seed;

/// <summary>Tipos de archivo iniciales; <see cref="TiposArchivoSeeder"/> los sincroniza a la BD.</summary>
public static class CatalogoTiposArchivo
{
    private static readonly string[] MimesPdf = ["application/pdf"];
    private static readonly string[] MimesImagen = ["image/jpeg", "image/png", "image/webp"];
    private static readonly string[] MimesOfimatica =
    [
        "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
    ];

    public static readonly (
        string Codigo,
        string Nombre,
        RecursoArchivo Recurso,
        string[] TiposContenido,
        int TamanoMaximoMb,
        int? MaximoPorRecurso)[] Filas =
    [
        (TipoArchivoCatalogo.CodigoEvidenciaTarea,
            "Evidencia de tarea",
            RecursoArchivo.Tarea,
            [.. MimesPdf, .. MimesImagen],
            10,
            null),

        (TipoArchivoCatalogo.CodigoEvidenciaEvento,
            "Evidencia de evento",
            RecursoArchivo.Accidente,
            [.. MimesPdf, .. MimesImagen],
            10,
            null),

        (TipoArchivoCatalogo.CodigoAnexoDocumento,
            "Anexo de documento",
            RecursoArchivo.Documento,
            [.. MimesPdf, .. MimesOfimatica],
            10,
            null),

        (TipoArchivoCatalogo.CodigoDocumentoIdentidad,
            "Documento de identidad",
            RecursoArchivo.Vinculo,
            [.. MimesPdf, "image/jpeg", "image/png"],
            5,
            1),

        (TipoArchivoCatalogo.CodigoFotografia,
            "Fotografía de perfil",
            RecursoArchivo.Vinculo,
            MimesImagen,
            2,
            1),
        // D31, HU-121: logos de la empresa. Sin SVG, porque puede llevar código.
        (TipoArchivoCatalogo.CodigoLogoClaro,
            "Logo para fondo claro",
            RecursoArchivo.Empresa,
            ["image/png", "image/jpeg", "image/webp"],
            1,
            1),
        (TipoArchivoCatalogo.CodigoLogoOscuro,
            "Logo para fondo oscuro",
            RecursoArchivo.Empresa,
            ["image/png", "image/jpeg", "image/webp"],
            1,
            1),
    ];
}
