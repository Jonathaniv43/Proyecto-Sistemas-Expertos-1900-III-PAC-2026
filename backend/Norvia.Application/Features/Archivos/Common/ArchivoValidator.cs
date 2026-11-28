using Norvia.Application.Common.Resultados;
using Norvia.Domain.Entities.Catalogos;
using Norvia.Domain.Enums;

namespace Norvia.Application.Features.Archivos.Common;

/// <summary>
/// Valida un archivo a subir contra el catálogo TipoArchivo: tipo/recurso, MIME, tamaño y firma real (magic bytes).
/// Se inyecta en cada servicio de subida; no es un AbstractValidator de FluentValidation porque necesita BD.
/// </summary>
public sealed class ArchivoValidator(IArchivoValidatorRepositorio repo)
{
    public async Task<Resultado<TipoArchivoCatalogo>> ValidarAsync(
        SubirArchivoComando cmd, RecursoArchivo recursoEsperado, CancellationToken ct)
    {
        var tipo = await repo.BuscarTipoArchivoAsync(cmd.CodigoTipoArchivo, ct);
        if (tipo is null || !tipo.Activo) return Errores.TipoArchivoNoValido;
        if (tipo.Recurso != recursoEsperado) return Errores.TipoArchivoRecursoInvalido;
        if (!tipo.TiposContenido.Contains(cmd.TipoContenido, StringComparer.OrdinalIgnoreCase))
            return Errores.MimeNoPermitido;
        if (cmd.TamanoBytes > tipo.TamanoMaximoMb * 1024L * 1024L)
            return Errores.ArchivoDemasiadoGrande;
        if (!await ValidarFirmaAsync(cmd.Contenido, cmd.TipoContenido))
            return Errores.FirmaArchivoInvalida;

        return tipo;
    }

    private static async Task<bool> ValidarFirmaAsync(Stream stream, string contentType)
    {
        if (!stream.CanSeek) return true; // si no podemos verificar, dejamos pasar (el contenido ya fue copiado)
        var buf = new byte[12];
        int n = await stream.ReadAsync(buf, 0, 12);
        stream.Position = 0;

        return contentType.ToLowerInvariant() switch
        {
            "application/pdf" =>
                n >= 4 && buf[0] == 0x25 && buf[1] == 0x50 && buf[2] == 0x44 && buf[3] == 0x46,
            "image/jpeg" =>
                n >= 3 && buf[0] == 0xFF && buf[1] == 0xD8 && buf[2] == 0xFF,
            "image/png" =>
                n >= 8 && buf[0] == 0x89 && buf[1] == 0x50 && buf[2] == 0x4E && buf[3] == 0x47,
            "image/webp" =>
                n >= 12 && buf[8] == 0x57 && buf[9] == 0x45 && buf[10] == 0x42 && buf[11] == 0x50,
            // DOCX y XLSX son archivos ZIP
            "application/vnd.openxmlformats-officedocument.wordprocessingml.document" or
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" =>
                n >= 2 && buf[0] == 0x50 && buf[1] == 0x4B,
            _ => false,
        };
    }
}
