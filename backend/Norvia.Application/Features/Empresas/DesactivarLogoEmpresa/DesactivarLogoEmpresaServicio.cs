using Norvia.Application.Common.Auditoria;
using Norvia.Application.Common.CasosDeUso;
using Norvia.Application.Common.Interfaces;
using Norvia.Application.Common.Resultados;
using Norvia.Application.Features.Empresas.DTOs;
using Norvia.Application.Features.Empresas.DesactivarLogoEmpresa.DTOs;

namespace Norvia.Application.Features.Empresas.DesactivarLogoEmpresa;

/// <summary>
/// HU-121: quita el logo de un tipo (lo desactiva; queda en el historial). Solo admin_empresa (RN-97). Si no hay logo
/// activo de ese tipo, no cambia nada y responde la marca vigente.
/// </summary>
public sealed class DesactivarLogoEmpresaServicio(
    IDesactivarLogoEmpresaRepositorio repositorio,
    ArmadorMarcaEmpresa armador,
    IUnidadDeTrabajo unidadDeTrabajo,
    ITenantActual sesion,
    Auditor auditor) : IServicioCasoDeUso
{
    public async Task<Resultado<MarcaEmpresaResponseDto>> EjecutarAsync(
        string tipo, DesactivarLogoEmpresaRequestDto request, CancellationToken ct)
    {
        if (sesion.EmpresaId is not Guid empresaId) return Errores.EmpresaNoEncontrada;
        if (!ArmadorMarcaEmpresa.EsTipoLogo(tipo)) return Errores.TipoLogoInvalido;

        var (existe, color) = await repositorio.BuscarColorAsync(empresaId, ct);
        if (!existe) return Errores.EmpresaNoEncontrada;

        var activos = await repositorio.LogosActivosDelTipoAsync(tipo, ct);
        if (activos.Count > 0)
        {
            foreach (var archivo in activos) archivo.Activo = false;
            auditor.Registrar(AccionesAuditoria.EmpresaLogoQuitado, EntidadesAuditoria.Empresa, empresaId,
                new { tipo, archivoIds = activos.Select(a => a.Id) });
            await unidadDeTrabajo.GuardarCambiosAsync(ct);
        }

        return await armador.ArmarAsync(color, await repositorio.LogosActivosAsync(ct), ct);
    }
}
