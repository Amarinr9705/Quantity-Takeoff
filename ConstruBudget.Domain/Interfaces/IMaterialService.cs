using ConstruBudget.Domain.Entities;

namespace ConstruBudget.Domain.Interfaces;

/// <summary>
/// Lógica de negocio de materiales. Trabaja con entidades de dominio;
/// la capa API mapea desde/hacia DTOs.
/// </summary>
public interface IMaterialService
{
    /// <summary>Lista los materiales ordenados por nombre.</summary>
    Task<IReadOnlyList<Material>> GetAllAsync();

    /// <summary>Trae un material por id. Lanza NotFoundException si no existe.</summary>
    Task<Material> GetByIdAsync(int id);

    Task<Material> CreateAsync(Material material);

    /// <summary>Actualiza un material. Lanza NotFoundException si no existe.</summary>
    Task<Material> UpdateAsync(int id, Material material);

    /// <summary>
    /// Actualiza solo el precio unitario de un material (caso de uso frecuente).
    /// Lanza NotFoundException si no existe.
    /// </summary>
    Task<Material> UpdatePriceAsync(int id, decimal unitPrice);

    /// <summary>Elimina un material. Lanza NotFoundException si no existe.</summary>
    Task DeleteAsync(int id);
}
