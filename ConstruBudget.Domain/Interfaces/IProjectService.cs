using ConstruBudget.Domain.Entities;

namespace ConstruBudget.Domain.Interfaces;

/// <summary>
/// Lógica de negocio de proyectos y de sus cantidades de obra.
/// Trabaja con entidades de dominio; la capa API mapea desde/hacia DTOs.
/// </summary>
public interface IProjectService
{
    /// <summary>
    /// Crea un proyecto validando que el cliente exista.
    /// Lanza NotFoundException si el cliente no existe.
    /// </summary>
    Task<Project> CreateProjectAsync(Project project);

    /// <summary>
    /// Agrega una actividad (cantidad de obra) a un proyecto, validando que el
    /// proyecto y la actividad existan y que no esté ya agregada.
    /// Lanza NotFoundException / DomainException según corresponda.
    /// </summary>
    Task<ProjectActivity> AddActivityAsync(ProjectActivity projectActivity);
}
