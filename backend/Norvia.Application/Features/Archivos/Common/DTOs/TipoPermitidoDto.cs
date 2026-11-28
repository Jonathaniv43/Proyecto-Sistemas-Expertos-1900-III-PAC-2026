namespace Norvia.Application.Features.Archivos.Common.DTOs;

public sealed record TipoPermitidoDto(
    string Codigo,
    string Nombre,
    IReadOnlyList<string> Formatos,
    decimal TamanoMaximoMb,
    int? MaximoPorRecurso
);
