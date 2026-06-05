using ConstruBudget.DataAccess.Context;
using ConstruBudget.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ConstruBudget.DataAccess.Repositories;

/// <summary>
/// Implementación genérica del repositorio sobre EF Core.
/// </summary>
public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly AppDbContext Context;
    protected readonly DbSet<T> DbSet;

    public GenericRepository(AppDbContext context)
    {
        Context = context;
        DbSet = context.Set<T>();
    }

    public async Task<IReadOnlyList<T>> GetAllAsync()
        => await DbSet.AsNoTracking().ToListAsync();

    public async Task<T?> GetByIdAsync(int id)
        => await DbSet.FindAsync(id);

    public async Task AddAsync(T entity)
        => await DbSet.AddAsync(entity);

    public void Update(T entity)
        => DbSet.Update(entity);

    public void Delete(T entity)
        => DbSet.Remove(entity);

    public async Task<int> SaveChangesAsync()
        => await Context.SaveChangesAsync();
}
