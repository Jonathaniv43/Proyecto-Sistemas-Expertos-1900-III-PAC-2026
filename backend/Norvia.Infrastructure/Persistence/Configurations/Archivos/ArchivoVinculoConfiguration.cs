using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Norvia.Domain.Entities.Archivos;

namespace Norvia.Infrastructure.Persistence.Configurations.Archivos;

public class ArchivoVinculoConfiguration : IEntityTypeConfiguration<ArchivoVinculo>
{
    public void Configure(EntityTypeBuilder<ArchivoVinculo> b)
    {
        b.HasKey(av => new { av.EmpresaId, av.VinculoEmpresaId, av.ArchivoId });
        b.Property(av => av.EmpresaId).IsRequired();

        b.HasOne(av => av.VinculoEmpresa).WithMany()
            .HasForeignKey(av => new { av.EmpresaId, av.VinculoEmpresaId })
            .HasPrincipalKey(v => new { v.EmpresaId, v.Id });

        b.HasOne(av => av.Archivo).WithMany()
            .HasForeignKey(av => new { av.EmpresaId, av.ArchivoId })
            .HasPrincipalKey(a => new { a.EmpresaId, a.Id });
    }
}
