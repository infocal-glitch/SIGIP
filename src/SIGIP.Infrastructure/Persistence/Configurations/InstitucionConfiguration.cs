using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGIP.Domain.Entities;

namespace SIGIP.Infrastructure.Persistence.Configurations;

public class InstitucionConfiguration : IEntityTypeConfiguration<Institucion>
{
    public void Configure(EntityTypeBuilder<Institucion> builder)
    {
        builder.ToTable("Instituciones");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Nombre).IsRequired().HasMaxLength(200);
        builder.Property(x => x.NombreCorto).IsRequired().HasMaxLength(20);
        builder.Property(x => x.NIT).HasMaxLength(30);
        builder.Property(x => x.ColorPrimario).HasMaxLength(10);
        builder.Property(x => x.ColorSecundario).HasMaxLength(10);
        builder.HasIndex(x => x.NombreCorto);

        builder.HasMany(x => x.Sedes)
            .WithOne(x => x.Institucion)
            .HasForeignKey(x => x.InstitucionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
