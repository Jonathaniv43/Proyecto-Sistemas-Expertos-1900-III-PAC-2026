using Norvia.Application.Common.Auditoria;
using Norvia.Application.Common.CasosDeUso;
using Norvia.Application.Common.Interfaces;
using Norvia.Application.Common.Resultados;
using Norvia.Application.Features.Empresas.DTOs;
using Norvia.Application.Features.Empresas.ActualizarColorMarca.DTOs;

namespace Norvia.Application.Features.Empresas.ActualizarColorMarca;

/// <summary>HU-121: guarda el color de marca de la empresa de la sesión (D31). Solo admin_empresa (RN-97).</summary>
public sealed class ActualizarColorMarcaServicio(
    IActualizarColorMarcaRepositorio repositorio,
    ArmadorMarcaEmpresa armador,
    IUnidadDeTrabajo unidadDeTrabajo,
    ITenantActual sesion,
    Auditor auditor) : IServicioCasoDeUso
{
    public async Task<Resultado<MarcaEmpresaResponseDto>> EjecutarAsync(
        ActualizarColorMarcaRequestDto request, CancellationToken ct)
    {
        if (sesion.EmpresaId is not Guid empresaId) return Errores.EmpresaNoEncontrada;

        var empresa = await repositorio.BuscarAsync(empresaId, ct);
        if (empresa is null) return Errores.EmpresaNoEncontrada;

        var color = request.ColorMarca!.ToUpperInvariant();
        if (empresa.ColorMarca != color)
        {
            auditor.Registrar(AccionesAuditoria.EmpresaColorActualizado, EntidadesAuditoria.Empresa, empresa.Id,
                new { anterior = empresa.ColorMarca, colorMarca = color });
            empresa.ColorMarca = color;
            await unidadDeTrabajo.GuardarCambiosAsync(ct);
        }

        return await armador.ArmarAsync(empresa.ColorMarca, await repositorio.LogosActivosAsync(ct), ct);
    }
}
