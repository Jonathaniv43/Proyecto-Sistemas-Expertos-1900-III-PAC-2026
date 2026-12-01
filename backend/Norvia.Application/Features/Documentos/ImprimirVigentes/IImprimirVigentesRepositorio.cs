using Norvia.Application.Features.Documentos.DTOs;
using Norvia.Application.Features.Documentos.ImprimirVigentes.DTOs;

namespace Norvia.Application.Features.Documentos.ImprimirVigentes;

public interface IImprimirVigentesRepositorio
{
    /// <summary>Los datos de la empresa de la sesión para la portada.</summary>
    Task<EmpresaImpresionDto> EmpresaAsync(CancellationToken ct);

    /// <summary>
    /// Las versiones vigentes de la empresa con su contenido y quién las aprobó: primero las políticas y después los
    /// procedimientos, cada grupo por título. Sin borradores ni versiones reemplazadas.
    /// </summary>
    Task<IReadOnlyList<DocumentoVigenteResponseDto>> VigentesAsync(CancellationToken ct);
}
