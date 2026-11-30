namespace Norvia.Application.Features.Panel.ObtenerVencimientosMes.DTOs;

/// <summary>
/// HU-089: el mes que se quiere ver, como <c>yyyy-MM</c>. Si no llega, es el mes en curso en hora de Honduras.
/// </summary>
public sealed record FiltroVencimientosDto(string? Mes = null)
{
    public const string FormatoMes = "yyyy-MM";
}
