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
    }
}
