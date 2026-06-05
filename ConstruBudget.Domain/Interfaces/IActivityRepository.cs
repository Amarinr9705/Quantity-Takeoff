using ConstruBudget.Domain.Entities;

namespace ConstruBudget.Domain.Interfaces;

/// <summary>
/// Repositorio específico de Activity que carga el capítulo asociado,
/// necesario para listar actividades agrupadas por capítulo.
/// </summary>
public interface IActivityRepository : IGenericRepository<Activity>
{
    Task<IReadOnlyList<Activity>> GetAllWithChapterAsync();

    /// <summary>Trae una actividad con su capítulo, o null.</summary>
    Task<Activity?> GetWithChapterAsync(int id);
}
