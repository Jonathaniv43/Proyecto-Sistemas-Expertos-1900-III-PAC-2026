using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Norvia.Domain.Entities.Archivos;

namespace Norvia.Infrastructure.Persistence.Configurations.Archivos;

/// <summary>Logo de la empresa (D31): PK (EmpresaId, ArchivoId) y FK compuesta hacia Archivo (D15).</summary>
public class ArchivoEmpresaConfiguration : IEntityTypeConfiguration<ArchivoEmpresa>
{
    public void Configure(EntityTypeBuilder<ArchivoEmpresa> b)
    {
        b.HasKey(ae => new { ae.EmpresaId, ae.ArchivoId });

        b.HasOne(ae => ae.Empresa).WithMany()
            .HasForeignKey(ae => ae.EmpresaId);

        b.HasOne(ae => ae.Archivo).WithMany()
            .HasForeignKey(ae => new { ae.EmpresaId, ae.ArchivoId })
            .HasPrincipalKey(a => new { a.EmpresaId, a.Id });
    }
}
