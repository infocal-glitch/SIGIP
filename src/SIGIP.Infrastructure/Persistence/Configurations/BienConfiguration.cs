using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGIP.Domain.Entities;

namespace SIGIP.Infrastructure.Persistence.Configurations;

public class BienConfiguration : IEntityTypeConfiguration<Bien>
{
    public void Configure(EntityTypeBuilder<Bien> builder)
    {
        builder.ToTable("Bienes");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Codigo).IsRequired().HasMaxLength(50);
        builder.HasIndex(x => x.Codigo).IsUnique();
        builder.Property(x => x.Nombre).IsRequired().HasMaxLength(250);
        builder.Property(x => x.ValorAdquisicion).HasColumnType("numeric(14,2)");
        builder.Property(x => x.ValorActual).HasColumnType("numeric(14,2)");

        builder.HasOne(x => x.Categoria).WithMany().HasForeignKey(x => x.CategoriaId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Subcategoria).WithMany().HasForeignKey(x => x.SubcategoriaId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Marca).WithMany().HasForeignKey(x => x.MarcaId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Modelo).WithMany().HasForeignKey(x => x.ModeloId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.TipoBien).WithMany().HasForeignKey(x => x.TipoBienId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Estado).WithMany().HasForeignKey(x => x.EstadoId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Area).WithMany().HasForeignKey(x => x.AreaId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Responsable).WithMany().HasForeignKey(x => x.ResponsableId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne(x => x.Institucion).WithMany().HasForeignKey(x => x.InstitucionId).OnDelete(DeleteBehavior.Restrict);
    }
}
