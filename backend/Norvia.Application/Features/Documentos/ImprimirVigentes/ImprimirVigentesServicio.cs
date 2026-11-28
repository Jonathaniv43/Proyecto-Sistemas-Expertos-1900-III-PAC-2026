using Norvia.Application.Common.CasosDeUso;
using Norvia.Application.Common.Interfaces;
using Norvia.Application.Common.Resultados;
using Norvia.Application.Features.Documentos.ImprimirVigentes.DTOs;

namespace Norvia.Application.Features.Documentos.ImprimirVigentes;

/// <summary>
/// HU-076: junta las versiones vigentes de la empresa (RN-51) con los datos de la portada, para imprimirlas en un solo
/// documento. Se arma al pedirlo y no se guarda nada (RN-52): el PDF lo genera el navegador.
/// </summary>
public sealed class ImprimirVigentesServicio(IImprimirVigentesRepositorio repositorio, IReloj reloj) : IServicioCasoDeUso
{
    public async Task<Resultado<ImpresionDocumentosVigentesResponseDto>> EjecutarAsync(CancellationToken ct)
    {
        var empresa = await repositorio.EmpresaAsync(ct);
        var documentos = await repositorio.VigentesAsync(ct);
        var generadoEn = await reloj.AhoraAsync(ct);
        return new ImpresionDocumentosVigentesResponseDto(empresa, generadoEn, documentos);
    }
}
