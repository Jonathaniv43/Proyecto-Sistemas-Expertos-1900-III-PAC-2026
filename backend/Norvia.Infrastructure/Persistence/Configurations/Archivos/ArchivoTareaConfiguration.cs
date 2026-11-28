using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Norvia.Domain.Entities.Archivos;

namespace Norvia.Infrastructure.Persistence.Configurations.Archivos;

public class ArchivoTareaConfiguration : IEntityTypeConfiguration<ArchivoTarea>
{
    public void Configure(EntityTypeBuilder<ArchivoTarea> b)
    {
        b.HasKey(at => new { at.EmpresaId, at.TareaId, at.ArchivoId });
        b.Property(at => at.EmpresaId).IsRequired();

        b.HasOne(at => at.Tarea).WithMany()
            .HasForeignKey(at => new { at.EmpresaId, at.TareaId })
            .HasPrincipalKey(t => new { t.EmpresaId, t.Id });

        b.HasOne(at => at.Archivo).WithMany()
            .HasForeignKey(at => new { at.EmpresaId, at.ArchivoId })
            .HasPrincipalKey(a => new { a.EmpresaId, a.Id });
    }
}
