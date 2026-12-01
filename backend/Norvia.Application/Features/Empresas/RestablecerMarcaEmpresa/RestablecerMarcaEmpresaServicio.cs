using Norvia.Application.Common.Auditoria;
using Norvia.Application.Common.CasosDeUso;
using Norvia.Application.Common.Interfaces;
using Norvia.Application.Common.Resultados;
using Norvia.Application.Features.Empresas.DTOs;

namespace Norvia.Application.Features.Empresas.RestablecerMarcaEmpresa;

/// <summary>
/// HU-121: vuelve al tema de Norvia (D31). Deja el color vacío y desactiva los logos, sin borrarlos. Solo
/// admin_empresa (RN-97).
/// </summary>
public sealed class RestablecerMarcaEmpresaServicio(
    IRestablecerMarcaEmpresaRepositorio repositorio,
    IUnidadDeTrabajo unidadDeTrabajo,
    ITenantActual sesion,
    Auditor auditor) : IServicioCasoDeUso
{
    public async Task<Resultado<MarcaEmpresaResponseDto>> EjecutarAsync(CancellationToken ct)
    {
        if (sesion.EmpresaId is not Guid empresaId) return Errores.EmpresaNoEncontrada;

        var empresa = await repositorio.BuscarAsync(empresaId, ct);
        if (empresa is null) return Errores.EmpresaNoEncontrada;

        var logos = await repositorio.LogosActivosAsync(ct);
        if (empresa.ColorMarca is not null || logos.Count > 0)
        {
            auditor.Registrar(AccionesAuditoria.EmpresaMarcaRestablecida, EntidadesAuditoria.Empresa, empresa.Id,
                new { colorAnterior = empresa.ColorMarca, logosQuitados = logos.Count });
            empresa.ColorMarca = null;
            foreach (var logo in logos) logo.Activo = false;
            await unidadDeTrabajo.GuardarCambiosAsync(ct);
        }

        return new MarcaEmpresaResponseDto(null, null, null);
    }
}
