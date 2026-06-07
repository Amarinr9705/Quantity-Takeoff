using ConstruBudget.Domain.Entities;

namespace ConstruBudget.Domain.Interfaces;

/// <summary>
/// Lógica de negocio de actividades de construcción. Las consultas devuelven la
/// actividad con su capítulo cargado, necesario para la respuesta.
/// </summary>
public interface IActivityService
{
    /// <summary>Lista las actividades con su capítulo, agrupadas/ordenadas por capítulo.</summary>
    Task<IReadOnlyList<Activity>> GetAllAsync();

    /// <summary>
    /// Trae una actividad con su capítulo. Lanza NotFoundException si no existe.
    /// </summary>
    Task<Activity> GetByIdAsync(int id);

    /// <summary>Crea una actividad y la devuelve recargada con su capítulo.</summary>
    Task<Activity> CreateAsync(Activity activity);

    /// <summary>
    /// Actualiza una actividad y la devuelve recargada con su capítulo.
    /// Lanza NotFoundException si no existe.
    /// </summary>
    Task<Activity> UpdateAsync(int id, Activity activity);

    /// <summary>Elimina una actividad. Lanza NotFoundException si no existe.</summary>
    Task DeleteAsync(int id);
}
