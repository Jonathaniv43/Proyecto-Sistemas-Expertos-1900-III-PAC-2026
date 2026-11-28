using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Norvia.Domain.Entities.Catalogos;

namespace Norvia.Infrastructure.Persistence.Configurations.Archivos;

public class TipoArchivoCatalogoConfiguration : IEntityTypeConfiguration<TipoArchivoCatalogo>
{
    public void Configure(EntityTypeBuilder<TipoArchivoCatalogo> b)
    {
        b.HasKey(t => t.Id);
        b.HasIndex(t => t.Codigo).IsUnique();

        b.Property(t => t.Codigo).HasMaxLength(50).IsRequired();
        b.Property(t => t.Nombre).HasMaxLength(100).IsRequired();
        b.EnumComoTexto(t => t.Recurso, 15);
        b.Property(t => t.TiposContenido).HasColumnType("text[]").IsRequired();
        b.Property(t => t.TamanoMaximoMb).IsRequired();
        b.Property(t => t.MaximoPorRecurso);
        b.Property(t => t.Activo).PorDefectoTrue();
    }
}
