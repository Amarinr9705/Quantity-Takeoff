using ConstruBudget.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConstruBudget.DataAccess.Configurations;

public class MaterialConfiguration : IEntityTypeConfiguration<Material>
{
    public void Configure(EntityTypeBuilder<Material> builder)
    {
        builder.HasKey(m => m.Id);

        builder.Property(m => m.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(m => m.Unit)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(m => m.Category)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(30);

        // Dinero: precisión explícita (evita el decimal(18,2) implícito con warning)
        builder.Property(m => m.UnitPrice)
            .IsRequired()
            .HasPrecision(18, 2);

        // Nombre de material único
        builder.HasIndex(m => m.Name).IsUnique();

        // Check: precio no negativo (última línea de defensa a nivel BD)
        builder.ToTable(t => t.HasCheckConstraint("CK_Material_UnitPrice", "[UnitPrice] >= 0"));
    }
}
