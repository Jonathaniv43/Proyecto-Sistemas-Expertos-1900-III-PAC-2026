using Norvia.Application.Common.CasosDeUso;
using Norvia.Application.Common.Interfaces;
using Norvia.Application.Common.Resultados;
using Norvia.Application.Features.Archivos.Common;
using Norvia.Application.Features.Archivos.Common.DTOs;
using Norvia.Domain.Entities.Acceso;
using Norvia.Domain.Enums;

namespace Norvia.Application.Features.Archivos.ListarArchivosDocumento;

/// <summary>
/// Lista los anexos de un documento. Admin y responsable_sst: todos los documentos.
/// Colaborador y encuestado: solo documentos con versión vigente (acceso de ruta lo permite).
/// PuedeSubir: admin/sst si el documento tiene versión en borrador (Fase 2).
/// </summary>
public sealed class ListarArchivosDocumentoServicio(
    IListarArchivosDocumentoRepositorio repo,
    IArchivoValidatorRepositorio catalogoRepo,
    ITenantActual sesion) : IServicioCasoDeUso
{
    public async Task<Resultado<ListaArchivosResponseDto>> EjecutarAsync(
        Guid documentoId, CancellationToken ct)
    {
        if (sesion.VinculoEmpresaId is not Guid vinculoId) return Errores.SinVinculo;

        if (!await repo.ExisteDocumentoAsync(documentoId, ct))
            return Errores.RecursoNoEncontrado;

        var rolId = await repo.RolDelVinculoAsync(vinculoId, ct);
        bool estaVigente = await repo.DocumentoEstaVigenteAsync(documentoId, ct);

        if (rolId is Rol.ColaboradorId or Rol.EncuestadoId && !estaVigente)
            return Errores.AccesoDenegado;

        bool tieneBorrador = await repo.DocumentoTieneVersionBorradorAsync(documentoId, ct);
        var puedeSubir = ReglaSubirArchivo.PuedeSubirEnDocumento(rolId, tieneBorrador);
        var tipos = puedeSubir
            ? await catalogoRepo.ListarTiposActivosAsync(RecursoArchivo.Documento, ct)
            : [];

        var contexto = new ContextoArchivoDocumento(documentoId, estaVigente);
        var puedeDesactivar = ReglaDesactivarArchivo.PuedeDesactivar(contexto, rolId, vinculoId);

        var archivos = (await repo.ListarAsync(documentoId, ct))
            .Select(a => a with { PuedeDesactivar = puedeDesactivar })
            .ToList();

        return new ListaArchivosResponseDto(puedeSubir, tipos, archivos);
    }
}
