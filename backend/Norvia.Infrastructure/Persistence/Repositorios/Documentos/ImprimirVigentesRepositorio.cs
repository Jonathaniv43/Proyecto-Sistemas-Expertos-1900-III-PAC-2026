using Microsoft.EntityFrameworkCore;
using Norvia.Application.Common.Interfaces;
using Norvia.Application.Features.Documentos.DTOs;
using Norvia.Application.Features.Documentos.ImprimirVigentes;
using Norvia.Application.Features.Documentos.ImprimirVigentes.DTOs;
using Norvia.Domain.Enums;
using Norvia.Infrastructure.Data;

namespace Norvia.Infrastructure.Persistence.Repositorios.Documentos;

// VersionDocumento, Documento y VinculoEmpresa son tablas de empresa: el filtro global limita a la sesión.
// Empresa es tabla raíz: se filtra explícitamente con ITenantActual.EmpresaId (RN-05, RN-06).
public sealed class ImprimirVigentesRepositorio(NorviaDbContext db, ITenantActual tenant) : IImprimirVigentesRepositorio
{
    public async Task<EmpresaImpresionDto> EmpresaAsync(CancellationToken ct)
    {
        var empresaId = tenant.EmpresaId
            ?? throw new InvalidOperationException("Se requiere una empresa en la sesión.");
        return await db.Empresa.AsNoTracking()
            .Where(e => e.Id == empresaId)
            .Select(e => new EmpresaImpresionDto(e.RazonSocial, e.RTN, e.Direccion))
            .SingleAsync(ct);
    }

    public async Task<IReadOnlyList<DocumentoVigenteResponseDto>> VigentesAsync(CancellationToken ct)
    {
        var filas = await db.VersionDocumento.AsNoTracking()
            .Where(v => v.Estado == EstadoVersionDocumento.Vigente)
            .OrderBy(v => v.Documento.TipoDocumento).ThenBy(v => v.Documento.Titulo)
            .Select(v => new
            {
                v.DocumentoId, v.Documento.Titulo, v.Documento.TipoDocumento, v.NumeroVersion, v.Contenido,
                AprobadaEn = v.AprobadaEn!.Value, AprobadaPor = v.AprobadaPor!.Persona
            })
            .ToListAsync(ct);
        return filas
            .Select(f => new DocumentoVigenteResponseDto(f.DocumentoId, f.Titulo, f.TipoDocumento, f.NumeroVersion,
                f.Contenido, f.AprobadaEn, f.AprobadaPor.NombreCompleto))
            .ToList();
    }
}
