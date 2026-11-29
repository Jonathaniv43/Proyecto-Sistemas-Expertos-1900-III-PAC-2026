using Norvia.Application.Common.CasosDeUso;
using Norvia.Application.Common.Interfaces;
using Norvia.Application.Common.Resultados;
using Norvia.Application.Features.Empresas.DTOs;

namespace Norvia.Application.Features.Empresas.ObtenerMarcaEmpresa;

/// <summary>
/// HU-121: color y logos vigentes de la empresa de la sesión. Lo leen los cuatro roles de empresa (RN-97), porque la
/// web los aplica a toda la app al iniciar la sesión.
/// </summary>
public sealed class ObtenerMarcaEmpresaServicio(
    IObtenerMarcaEmpresaRepositorio repositorio,
    ArmadorMarcaEmpresa armador,
    ITenantActual sesion) : IServicioCasoDeUso
{
    public async Task<Resultado<MarcaEmpresaResponseDto>> EjecutarAsync(CancellationToken ct)
    {
        if (sesion.EmpresaId is not Guid empresaId) return Errores.EmpresaNoEncontrada;

        var (existe, color) = await repositorio.BuscarColorAsync(empresaId, ct);
        if (!existe) return Errores.EmpresaNoEncontrada;

        return await armador.ArmarAsync(color, await repositorio.LogosActivosAsync(ct), ct);
    }
}
