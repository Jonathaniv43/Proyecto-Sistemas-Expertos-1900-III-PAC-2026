using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Norvia.Domain.Entities.Archivos;

namespace Norvia.Infrastructure.Persistence.Configurations.Archivos;

public class ArchivoAccidenteConfiguration : IEntityTypeConfiguration<ArchivoAccidente>
{
    public void Configure(EntityTypeBuilder<ArchivoAccidente> b)
    {
        b.HasKey(aa => new { aa.EmpresaId, aa.AccidenteId, aa.ArchivoId });
        b.Property(aa => aa.EmpresaId).IsRequired();

        b.HasOne(aa => aa.Accidente).WithMany()
            .HasForeignKey(aa => new { aa.EmpresaId, aa.AccidenteId })
            .HasPrincipalKey(a => new { a.EmpresaId, a.Id });

        b.HasOne(aa => aa.Archivo).WithMany()
            .HasForeignKey(aa => new { aa.EmpresaId, aa.ArchivoId })
            .HasPrincipalKey(a => new { a.EmpresaId, a.Id });
    }
}
