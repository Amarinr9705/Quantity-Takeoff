using ConstruBudget.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConstruBudget.DataAccess.Configurations;

public class ChapterConfiguration : IEntityTypeConfiguration<Chapter>
{
    public void Configure(EntityTypeBuilder<Chapter> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(c => c.Order)
            .IsRequired();

        // Nombre de capítulo único
        builder.HasIndex(c => c.Name).IsUnique();

        // 1:N Chapter -> Activity, Restrict (no se borra un capítulo con actividades)
        builder.HasMany(c => c.Activities)
            .WithOne(a => a.Chapter)
            .HasForeignKey(a => a.ChapterId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
