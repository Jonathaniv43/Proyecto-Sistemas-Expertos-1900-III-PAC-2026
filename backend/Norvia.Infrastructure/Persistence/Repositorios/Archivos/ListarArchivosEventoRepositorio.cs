using Microsoft.EntityFrameworkCore;
using Norvia.Application.Features.Archivos.Common.DTOs;
using Norvia.Application.Features.Archivos.ListarArchivosEvento;
using Norvia.Infrastructure.Data;

namespace Norvia.Infrastructure.Persistence.Repositorios.Archivos;

public sealed class ListarArchivosEventoRepositorio(NorviaDbContext db) : IListarArchivosEventoRepositorio
{
    public Task<bool> ExisteAccidenteAsync(Guid accidenteId, CancellationToken ct) =>
        db.Accidente.AnyAsync(a => a.Id == accidenteId, ct);

    public Task<short> RolDelVinculoAsync(Guid vinculoId, CancellationToken ct) =>
        db.VinculoEmpresa.AsNoTracking()
            .Where(v => v.Id == vinculoId)
            .Select(v => v.RolId)
            .SingleAsync(ct);

    public async Task<IReadOnlyList<ArchivoResponseDto>> ListarAsync(Guid accidenteId, CancellationToken ct) =>
        await db.ArchivoAccidente
            .AsNoTracking()
            .Where(aa => aa.AccidenteId == accidenteId && aa.Archivo.Activo)
            .Select(aa => new ArchivoResponseDto(
                aa.Archivo.Id,
                aa.Archivo.NombreOriginal,
                aa.Archivo.TipoContenido,
                aa.Archivo.TamanoBytes,
                aa.Archivo.FechaSubida,
                aa.Archivo.TipoArchivo.Codigo,
                aa.Archivo.Activo))
            .ToListAsync(ct);
}
