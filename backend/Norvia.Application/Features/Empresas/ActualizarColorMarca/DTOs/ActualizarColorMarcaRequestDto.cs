namespace Norvia.Application.Features.Empresas.ActualizarColorMarca.DTOs;

/// <summary>HU-121: color de marca en formato <c>#RRGGBB</c>; se guarda en mayúsculas.</summary>
public sealed record ActualizarColorMarcaRequestDto
{
    public string? ColorMarca { get; init; }
}
