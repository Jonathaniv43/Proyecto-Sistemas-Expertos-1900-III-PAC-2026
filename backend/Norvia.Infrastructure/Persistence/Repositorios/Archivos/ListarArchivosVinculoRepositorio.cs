using Microsoft.EntityFrameworkCore;
using Norvia.Application.Features.Archivos.Common.DTOs;
using Norvia.Application.Features.Archivos.ListarArchivosVinculo;
using Norvia.Domain.Entities.Catalogos;
using Norvia.Infrastructure.Data;

namespace Norvia.Infrastructure.Persistence.Repositorios.Archivos;

public sealed class ListarArchivosVinculoRepositorio(NorviaDbContext db) : IListarArchivosVinculoRepositorio
{
    public Task<bool> ExisteVinculoAsync(Guid vinculoEmpresaId, CancellationToken ct) =>
        db.VinculoEmpresa.AnyAsync(v => v.Id == vinculoEmpresaId, ct);

    public Task<short> RolDelVinculoAsync(Guid vinculoId, CancellationToken ct) =>
        db.VinculoEmpresa.AsNoTracking()
            .Where(v => v.Id == vinculoId)
            .Select(v => v.RolId)
            .SingleAsync(ct);

    public async Task<IReadOnlyList<ArchivoResponseDto>> ListarAsync(Guid vinculoEmpresaId, CancellationToken ct) =>
        await db.ArchivoVinculo
            .AsNoTracking()
            .Where(av => av.VinculoEmpresaId == vinculoEmpresaId && av.Archivo.Activo)
            .Select(av => new ArchivoResponseDto(
                av.Archivo.Id,
                av.Archivo.NombreOriginal,
                av.Archivo.TipoContenido,
                av.Archivo.TamanoBytes,
                av.Archivo.FechaSubida,
                av.Archivo.TipoArchivo.Codigo,
                av.Archivo.Activo))
            .ToListAsync(ct);

    public async Task<IReadOnlyList<ArchivoResponseDto>> ListarFotografiasAsync(Guid vinculoEmpresaId, CancellationToken ct) =>
        await db.ArchivoVinculo
            .AsNoTracking()
            .Where(av => av.VinculoEmpresaId == vinculoEmpresaId
                && av.Archivo.Activo
                && av.Archivo.TipoArchivo.Codigo == TipoArchivoCatalogo.CodigoFotografia)
            .Select(av => new ArchivoResponseDto(
                av.Archivo.Id,
                av.Archivo.NombreOriginal,
                av.Archivo.TipoContenido,
                av.Archivo.TamanoBytes,
                av.Archivo.FechaSubida,
                av.Archivo.TipoArchivo.Codigo,
                av.Archivo.Activo))
            .ToListAsync(ct);
}
