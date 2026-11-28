using Microsoft.EntityFrameworkCore;
using Norvia.Application.Features.Archivos.Common.DTOs;
using Norvia.Application.Features.Archivos.ListarArchivosDocumento;
using Norvia.Domain.Enums;
using Norvia.Infrastructure.Data;

namespace Norvia.Infrastructure.Persistence.Repositorios.Archivos;

public sealed class ListarArchivosDocumentoRepositorio(NorviaDbContext db) : IListarArchivosDocumentoRepositorio
{
    public Task<bool> ExisteDocumentoAsync(Guid documentoId, CancellationToken ct) =>
        db.Documento.AnyAsync(d => d.Id == documentoId, ct);

    public Task<bool> DocumentoEstaVigenteAsync(Guid documentoId, CancellationToken ct) =>
        db.VersionDocumento.AnyAsync(
            v => v.DocumentoId == documentoId && v.Estado == EstadoVersionDocumento.Vigente, ct);

    public Task<bool> DocumentoTieneVersionBorradorAsync(Guid documentoId, CancellationToken ct) =>
        db.VersionDocumento.AnyAsync(
            v => v.DocumentoId == documentoId && v.Estado == EstadoVersionDocumento.Borrador, ct);

    public Task<short> RolDelVinculoAsync(Guid vinculoId, CancellationToken ct) =>
        db.VinculoEmpresa.AsNoTracking()
            .Where(v => v.Id == vinculoId)
            .Select(v => v.RolId)
            .SingleAsync(ct);

    public async Task<IReadOnlyList<ArchivoResponseDto>> ListarAsync(Guid documentoId, CancellationToken ct) =>
        await db.ArchivoDocumento
            .AsNoTracking()
            .Where(ad => ad.DocumentoId == documentoId && ad.Archivo.Activo)
            .Select(ad => new ArchivoResponseDto(
                ad.Archivo.Id,
                ad.Archivo.NombreOriginal,
                ad.Archivo.TipoContenido,
                ad.Archivo.TamanoBytes,
                ad.Archivo.FechaSubida,
                ad.Archivo.TipoArchivo.Codigo,
                ad.Archivo.Activo))
            .ToListAsync(ct);
}
