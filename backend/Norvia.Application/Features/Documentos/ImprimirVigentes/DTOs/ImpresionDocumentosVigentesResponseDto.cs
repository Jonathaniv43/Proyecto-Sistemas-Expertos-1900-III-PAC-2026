using Norvia.Application.Features.Documentos.DTOs;

namespace Norvia.Application.Features.Documentos.ImprimirVigentes.DTOs;

/// <summary>Los datos de la empresa para la portada del documento impreso (HU-076).</summary>
public sealed record EmpresaImpresionDto(string RazonSocial, string Rtn, string? Direccion);

/// <summary>
/// HU-076: todas las versiones vigentes de la empresa en una sola respuesta, para que la web arme un solo documento con
/// portada y lo imprima o lo guarde como PDF. Si no hay vigentes, <see cref="Documentos"/> va vacío.
/// </summary>
public sealed record ImpresionDocumentosVigentesResponseDto(
    EmpresaImpresionDto Empresa,
    DateTime GeneradoEn,
    IReadOnlyList<DocumentoVigenteResponseDto> Documentos);
