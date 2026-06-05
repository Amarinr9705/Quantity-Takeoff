using ConstruBudget.Domain.Entities;

namespace ConstruBudget.Domain.Interfaces;

/// <summary>
/// Repositorio específico de Project con cargas profundas (Include/ThenInclude)
/// necesarias para el cálculo del presupuesto.
/// </summary>
public interface IProjectRepository : IGenericRepository<Project>
{
    /// <summary>
    /// Trae el proyecto con sus ProjectActivities, y para cada actividad sus
    /// ActivityMaterials con el Material y el Chapter incluidos. Devuelve null
    /// si el proyecto no existe.
    /// </summary>
    Task<Project?> GetProjectWithActivitiesAndMaterialsAsync(int projectId);

    /// <summary>Trae el proyecto con su cliente y sus cantidades de obra.</summary>
    Task<Project?> GetProjectDetailAsync(int projectId);

    /// <summary>Trae todos los proyectos con su cliente cargado.</summary>
    Task<IReadOnlyList<Project>> GetAllWithClientAsync();

    /// <summary>Último presupuesto generado (cabecera) de un proyecto, o null.</summary>
    Task<Budget?> GetLatestBudgetAsync(int projectId);

    /// <summary>Lista las cantidades de obra de un proyecto, con actividad y capítulo.</summary>
    Task<IReadOnlyList<ProjectActivity>> GetProjectActivitiesAsync(int projectId);

    /// <summary>Una cantidad de obra concreta con su actividad y capítulo, o null.</summary>
    Task<ProjectActivity?> GetProjectActivityAsync(int projectActivityId);

    /// <summary>Indica si la actividad ya está agregada al proyecto.</summary>
    Task<bool> ProjectActivityExistsAsync(int projectId, int activityId);
}
