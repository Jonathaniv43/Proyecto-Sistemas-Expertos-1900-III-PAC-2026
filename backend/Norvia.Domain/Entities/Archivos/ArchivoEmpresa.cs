using Norvia.Domain.Entities.Empresas;

namespace Norvia.Domain.Entities.Archivos;

/// <summary>
/// Enlace entre <see cref="Archivo"/> y la propia <see cref="Empresas.Empresa"/>: su logo para fondo claro y para
/// fondo oscuro (D31, HU-121). El recurso es la misma empresa, así que no repite otra columna de recurso.
/// </summary>
public class ArchivoEmpresa : ITieneEmpresa
{
    public Guid EmpresaId { get; set; }
    public Guid ArchivoId { get; set; }

    public Empresa Empresa { get; set; } = null!;
    public Archivo Archivo { get; set; } = null!;
}
