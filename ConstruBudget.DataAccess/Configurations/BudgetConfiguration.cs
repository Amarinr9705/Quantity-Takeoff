using ConstruBudget.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConstruBudget.DataAccess.Configurations;

public class BudgetConfiguration : IEntityTypeConfiguration<Budget>
{
    public void Configure(EntityTypeBuilder<Budget> builder)
    {
        builder.HasKey(b => b.Id);

        builder.Property(b => b.ProjectId).IsRequired();

        // Dinero: precisión explícita
        builder.Property(b => b.Total)
            .IsRequired()
            .HasPrecision(18, 2);

        // Valor por defecto en BD para la fecha de generación
        builder.Property(b => b.GeneratedAt)
            .HasDefaultValueSql("GETUTCDATE()");

        // La relación Project -> Budget (Cascade) ya quedó definida en ProjectConfiguration.
    }
}
