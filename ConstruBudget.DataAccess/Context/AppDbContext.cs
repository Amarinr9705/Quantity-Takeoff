using ConstruBudget.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace ConstruBudget.DataAccess.Context;

/// <summary>
/// Contexto de Entity Framework Core (Code-First). Todas las reglas de mapeo y
/// constraints viven en clases IEntityTypeConfiguration aplicadas desde el ensamblado.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Chapter> Chapters => Set<Chapter>();
    public DbSet<Activity> Activities => Set<Activity>();
    public DbSet<Material> Materials => Set<Material>();
    public DbSet<ActivityMaterial> ActivityMaterials => Set<ActivityMaterial>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ProjectActivity> ProjectActivities => Set<ProjectActivity>();
    public DbSet<Budget> Budgets => Set<Budget>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Aplica todas las IEntityTypeConfiguration de este ensamblado.
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        // Auditoría: para toda entidad que herede de AuditBase, CreatedAt usa un
        // default en BD (GETUTCDATE). Así las filas existentes se rellenan al migrar.
        foreach (var entityType in modelBuilder.Model.GetEntityTypes()
                     .Where(t => typeof(AuditBase).IsAssignableFrom(t.ClrType)))
        {
            modelBuilder.Entity(entityType.ClrType)
                .Property(nameof(AuditBase.CreatedAt))
                .HasDefaultValueSql("GETUTCDATE()");
        }
    }

    public override int SaveChanges()
    {
        StampAudit();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        StampAudit();
        return base.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Estampa CreatedAt al insertar y UpdatedAt al modificar, para toda entidad
    /// auditable. Centraliza la auditoría: ningún servicio ni repositorio se ocupa.
    /// </summary>
    private void StampAudit()
    {
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<AuditBase>())
        {
            if (entry.State == EntityState.Added)
                entry.Entity.CreatedAt = now;
            else if (entry.State == EntityState.Modified)
                entry.Entity.UpdatedAt = now;
        }
    }
}
