using ConstruBudget.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConstruBudget.DataAccess.Configurations;

/// <summary>
/// N:M explícita entre Activity y Material CON payload (el rendimiento Quantity).
/// </summary>
public class ActivityMaterialConfiguration : IEntityTypeConfiguration<ActivityMaterial>
{
    public void Configure(EntityTypeBuilder<ActivityMaterial> builder)
    {
        // PK compuesta
        builder.HasKey(am => new { am.ActivityId, am.MaterialId });

        // Rendimiento: requiere precisión fina (ej: 0.000018)
        builder.Property(am => am.Quantity)
            .IsRequired()
            .HasPrecision(18, 6);

        // Activity -> ActivityMaterial: Cascade (borrar la actividad limpia sus rendimientos)
        builder.HasOne(am => am.Activity)
            .WithMany(a => a.ActivityMaterials)
            .HasForeignKey(am => am.ActivityId)
            .OnDelete(DeleteBehavior.Cascade);

        // Material -> ActivityMaterial: Cascade (borrar el material limpia sus rendimientos)
        builder.HasOne(am => am.Material)
            .WithMany(m => m.ActivityMaterials)
            .HasForeignKey(am => am.MaterialId)
            .OnDelete(DeleteBehavior.Cascade);

        // Check: rendimiento estrictamente positivo
        builder.ToTable(t => t.HasCheckConstraint("CK_ActivityMaterial_Quantity", "[Quantity] > 0"));
    }
}
