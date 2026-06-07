using ConstruBudget.Domain.Entities;

namespace ConstruBudget.Domain.Interfaces;

/// <summary>
/// Lógica de negocio de las cantidades de obra (ProjectActivity) dentro de un
/// proyecto. Las consultas devuelven la entidad cargada con actividad y capítulo.
/// </summary>
public interface IProjectActivityService
{
    /// <summary>
    /// Trae una cantidad de obra con su actividad y capítulo.
    /// Lanza NotFoundException si no existe.
    /// </summary>
    Task<ProjectActivity> GetByIdAsync(int id);

    /// <summary>
    /// Agrega una actividad (cantidad de obra) a un proyecto, validando que el
    /// proyecto y la actividad existan y que no esté ya agregada. Devuelve la
    /// entidad recargada con su detalle.
    /// Lanza NotFoundException / DomainException según corresponda.
    /// </summary>
    Task<ProjectActivity> AddAsync(ProjectActivity projectActivity);

    /// <summary>
    /// Actualiza la cantidad y las notas de una cantidad de obra. Devuelve la
    /// entidad recargada con su detalle. Lanza NotFoundException si no existe.
    /// </summary>
    Task<ProjectActivity> UpdateAsync(int id, ProjectActivity changes);

    /// <summary>Elimina una cantidad de obra. Lanza NotFoundException si no existe.</summary>
    Task DeleteAsync(int id);
}
