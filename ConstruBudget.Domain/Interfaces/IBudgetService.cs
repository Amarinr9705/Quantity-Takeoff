using ConstruBudget.Domain.Models;

namespace ConstruBudget.Domain.Interfaces;

/// <summary>
/// Corazón del sistema: calcula materiales y costos de un proyecto.
/// Devuelve un modelo de dominio (BudgetResult); la capa API lo mapea a su DTO.
/// </summary>
public interface IBudgetService
{
    /// <summary>
    /// Calcula el presupuesto del proyecto, persiste la cabecera (Budget) y
    /// devuelve el desglose completo. Lanza DomainException si el proyecto no
    /// tiene actividades; NotFoundException si el proyecto no existe.
    /// </summary>
    Task<BudgetResult> GenerateBudgetAsync(int projectId);

    /// <summary>
    /// Recalcula y devuelve el desglose del último presupuesto generado.
    /// Lanza NotFoundException si el proyecto o el presupuesto no existen.
    /// </summary>
    Task<BudgetResult> GetLatestBudgetAsync(int projectId);
}
