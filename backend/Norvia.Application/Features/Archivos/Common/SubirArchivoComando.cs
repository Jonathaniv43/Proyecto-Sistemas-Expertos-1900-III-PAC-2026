namespace Norvia.Application.Features.Archivos.Common;

/// <summary>Datos del archivo que el controlador extrae de IFormFile antes de llamar al servicio de caso de uso.</summary>
public sealed record SubirArchivoComando(
    Stream Contenido,
    string NombreOriginal,
    string TipoContenido,
    long TamanoBytes,
    string CodigoTipoArchivo
);
