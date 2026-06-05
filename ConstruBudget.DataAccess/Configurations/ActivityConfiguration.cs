using ConstruBudget.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConstruBudget.DataAccess.Configurations;

public class ActivityConfiguration : IEntityTypeConfiguration<Activity>
{
    public void Configure(EntityTypeBuilder<Activity> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Name)
            .IsRequired()
            .HasMaxLength(150);

        // Enum como string (BD legible)
        builder.Property(a => a.Unit)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(a => a.ChapterId).IsRequired();

        // No repetir una actividad dentro del mismo capítulo
        builder.HasIndex(a => new { a.ChapterId, a.Name }).IsUnique();

        // 1:N Activity -> ProjectActivity, Restrict (no borrar actividad usada en proyectos)
        builder.HasMany(a => a.ProjectActivities)
            .WithOne(pa => pa.Activity)
            .HasForeignKey(pa => pa.ActivityId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
