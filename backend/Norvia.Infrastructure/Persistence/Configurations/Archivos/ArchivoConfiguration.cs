using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Norvia.Domain.Entities.Archivos;

namespace Norvia.Infrastructure.Persistence.Configurations.Archivos;

public class ArchivoConfiguration : IEntityTypeConfiguration<Archivo>
{
    public void Configure(EntityTypeBuilder<Archivo> b)
    {
        b.HasKey(a => a.Id);
        b.TablaDeEmpresa();

        b.Property(a => a.ClaveObjeto).HasMaxLength(500).IsRequired();
        b.Property(a => a.NombreOriginal).HasMaxLength(260).IsRequired();
        b.Property(a => a.TipoContenido).HasMaxLength(100).IsRequired();
        b.Property(a => a.TamanoBytes).IsRequired();
        b.Property(a => a.HashSha256).HasMaxLength(64).IsRequired();
        b.Property(a => a.FechaSubida).FechaDelServidor();
        b.Property(a => a.Activo).PorDefectoTrue();

        b.HasOne(a => a.TipoArchivo).WithMany()
            .HasForeignKey(a => a.TipoArchivoId);

        // FK compuesta hacia VinculoEmpresa para mantener el aislamiento (D15).
        b.HasOne(a => a.SubidoPor).WithMany()
            .HasForeignKey(a => new { a.EmpresaId, a.SubidoPorId })
            .HasPrincipalKey(v => new { v.EmpresaId, v.Id });

        b.HasOne<Norvia.Domain.Entities.Empresas.Empresa>().WithMany()
            .HasForeignKey(a => a.EmpresaId);

        b.HasIndex(a => new { a.EmpresaId, a.TipoArchivoId, a.Activo });
    }
}
