using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Norvia.Domain.Entities.Archivos;

namespace Norvia.Infrastructure.Persistence.Configurations.Archivos;

public class ArchivoDocumentoConfiguration : IEntityTypeConfiguration<ArchivoDocumento>
{
    public void Configure(EntityTypeBuilder<ArchivoDocumento> b)
    {
        b.HasKey(ad => new { ad.EmpresaId, ad.DocumentoId, ad.ArchivoId });
        b.Property(ad => ad.EmpresaId).IsRequired();

        b.HasOne(ad => ad.Documento).WithMany()
            .HasForeignKey(ad => new { ad.EmpresaId, ad.DocumentoId })
            .HasPrincipalKey(d => new { d.EmpresaId, d.Id });

        b.HasOne(ad => ad.Archivo).WithMany()
            .HasForeignKey(ad => new { ad.EmpresaId, ad.ArchivoId })
            .HasPrincipalKey(a => new { a.EmpresaId, a.Id });
    }
}
