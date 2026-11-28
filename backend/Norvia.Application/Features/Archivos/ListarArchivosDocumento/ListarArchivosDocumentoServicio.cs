using Norvia.Application.Common.CasosDeUso;
using Norvia.Application.Common.Interfaces;
using Norvia.Application.Common.Resultados;
using Norvia.Application.Features.Archivos.Common;
using Norvia.Application.Features.Archivos.Common.DTOs;
using Norvia.Domain.Entities.Acceso;

namespace Norvia.Application.Features.Archivos.ListarArchivosDocumento;

/// <summary>
/// Lista los anexos de un documento. Admin y responsable_sst: todos los documentos.
/// Colaborador y encuestado: solo documentos con versión vigente (acceso de ruta lo permite).
/// </summary>
public sealed class ListarArchivosDocumentoServicio(
    IListarArchivosDocumentoRepositorio repo,
    ITenantActual sesion) : IServicioCasoDeUso
{
    public async Task<Resultado<IReadOnlyList<ArchivoResponseDto>>> EjecutarAsync(
        Guid documentoId, CancellationToken ct)
    {
        if (sesion.VinculoEmpresaId is not Guid vinculoId) return Errores.SinVinculo;

        if (!await repo.ExisteDocumentoAsync(documentoId, ct))
            return Errores.RecursoNoEncontrado;

        var rolId = await repo.RolDelVinculoAsync(vinculoId, ct);
        if (rolId is Rol.ColaboradorId or Rol.EncuestadoId)
        {
            if (!await repo.DocumentoEstaVigenteAsync(documentoId, ct))
                return Errores.AccesoDenegado;
        }

        return Resultado<IReadOnlyList<ArchivoResponseDto>>.Exito(
            await repo.ListarAsync(documentoId, ct));
    }
}
