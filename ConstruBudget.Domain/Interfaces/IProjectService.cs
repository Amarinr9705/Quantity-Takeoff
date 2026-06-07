using ConstruBudget.Domain.Entities;

namespace ConstruBudget.Domain.Interfaces;

/// <summary>
/// Lógica de negocio de proyectos. Trabaja con entidades de dominio; la capa API
/// mapea desde/hacia DTOs. Las consultas devuelven la entidad ya cargada con el
/// detalle necesario para la respuesta.
/// </summary>
public interface IProjectService
{
    /// <summary>Lista todos los proyectos con su cliente cargado.</summary>
    Task<IReadOnlyList<Project>> GetAllAsync();

    /// <summary>
    /// Trae un proyecto con su detalle (cliente + cantidades de obra).
    /// Lanza NotFoundException si no existe.
    /// </summary>
    Task<Project> GetByIdAsync(int id);

    /// <summary>
    /// Crea un proyecto validando que el cliente exista. Devuelve el proyecto
    /// recargado con su detalle. Lanza NotFoundException si el cliente no existe.
    /// </summary>
    Task<Project> CreateProjectAsync(Project project);

    /// <summary>
    /// Actualiza un proyecto validando que exista y que el cliente exista.
    /// Devuelve el proyecto recargado con su detalle.
    /// Lanza NotFoundException según corresponda.
    /// </summary>
    Task<Project> UpdateAsync(int id, Project project);

    /// <summary>Elimina un proyecto. Lanza NotFoundException si no existe.</summary>
    Task DeleteAsync(int id);

    /// <summary>
    /// Lista las cantidades de obra de un proyecto, validando que exista.
    /// Lanza NotFoundException si el proyecto no existe.
    /// </summary>
    Task<IReadOnlyList<ProjectActivity>> GetActivitiesAsync(int projectId);
}
