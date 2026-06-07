using ConstruBudget.Domain.Entities;

namespace ConstruBudget.Domain.Interfaces;

/// <summary>
/// Lógica de negocio de capítulos de obra. Trabaja con entidades de dominio;
/// la capa API mapea desde/hacia DTOs.
/// </summary>
public interface IChapterService
{
    /// <summary>Lista los capítulos ordenados por su orden de presentación.</summary>
    Task<IReadOnlyList<Chapter>> GetAllAsync();

    /// <summary>Trae un capítulo por id. Lanza NotFoundException si no existe.</summary>
    Task<Chapter> GetByIdAsync(int id);

    Task<Chapter> CreateAsync(Chapter chapter);

    /// <summary>Actualiza un capítulo. Lanza NotFoundException si no existe.</summary>
    Task<Chapter> UpdateAsync(int id, Chapter chapter);

    /// <summary>Elimina un capítulo. Lanza NotFoundException si no existe.</summary>
    Task DeleteAsync(int id);
}
