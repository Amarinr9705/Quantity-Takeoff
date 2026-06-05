namespace ConstruBudget.Domain.Interfaces;

/// <summary>
/// Contrato genérico de acceso a datos para cualquier entidad.
/// </summary>
public interface IGenericRepository<T> where T : class
{
    Task<IReadOnlyList<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);
    Task AddAsync(T entity);
    void Update(T entity);
    void Delete(T entity);
    Task<int> SaveChangesAsync();
}
