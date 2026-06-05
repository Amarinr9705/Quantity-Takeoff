using ConstruBudget.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConstruBudget.DataAccess.Configurations;

public class ProjectActivityConfiguration : IEntityTypeConfiguration<ProjectActivity>
{
    public void Configure(EntityTypeBuilder<ProjectActivity> builder)
    {
        builder.HasKey(pa => pa.Id);

        builder.Property(pa => pa.ProjectId).IsRequired();
        builder.Property(pa => pa.ActivityId).IsRequired();

        // Cantidad de obra: precisión media
        builder.Property(pa => pa.Quantity)
            .IsRequired()
            .HasPrecision(18, 4);

        builder.Property(pa => pa.Notes)
            .HasMaxLength(500);

        // No agregar la misma actividad dos veces al mismo proyecto
        builder.HasIndex(pa => new { pa.ProjectId, pa.ActivityId }).IsUnique();

        // Check: cantidad de obra estrictamente positiva
        builder.ToTable(t => t.HasCheckConstraint("CK_ProjectActivity_Quantity", "[Quantity] > 0"));

        // Las relaciones (Project Cascade / Activity Restrict) ya quedaron definidas
        // en ProjectConfiguration y ActivityConfiguration respectivamente. Esa
        // combinación es la que evita el error "multiple cascade paths" de SQL Server.
    }
}
