namespace Norvia.Application.Features.Empresas.DTOs;

/// <summary>
/// Composición de la comisión dentro del perfil (HU-028). Todo es <c>null</c> si falta el número de
/// trabajadores permanentes; con menos de 10, <c>Obligatoria</c> es <c>false</c> y los conteos son 0.
/// </summary>
public sealed record ComisionResponseDto(
    bool? Obligatoria,
    int? RepresentantesPorParte,
    int? SuplentesPorParte);
