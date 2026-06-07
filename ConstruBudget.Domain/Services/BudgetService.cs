using ConstruBudget.Domain.Entities;
using ConstruBudget.Domain.Exceptions;
using ConstruBudget.Domain.Interfaces;
using ConstruBudget.Domain.Models;

namespace ConstruBudget.Domain.Services;

/// <summary>
/// Calcula materiales y costos de un proyecto a partir de las cantidades de obra
/// y los rendimientos. Persiste solo la cabecera (Budget); el desglose se
/// recalcula y se devuelve en un modelo de dominio (BudgetResult).
/// </summary>
public class BudgetService : IBudgetService
{
    private readonly IProjectRepository _projectRepository;
    private readonly IGenericRepository<Budget> _budgetRepository;

    public BudgetService(
        IProjectRepository projectRepository,
        IGenericRepository<Budget> budgetRepository)
    {
        _projectRepository = projectRepository;
        _budgetRepository = budgetRepository;
    }

    public async Task<BudgetResult> GenerateBudgetAsync(int projectId)
    {
        var project = await _projectRepository.GetProjectWithActivitiesAndMaterialsAsync(projectId)
            ?? throw new NotFoundException("Proyecto", projectId);

        // Validación de negocio: no se puede presupuestar un proyecto sin actividades.
        if (project.ProjectActivities.Count == 0)
            throw new DomainException("El proyecto no tiene actividades; no se puede generar el presupuesto.");

        var result = Calculate(project);

        // Persiste la cabecera "congelada".
        var header = new Budget
        {
            ProjectId = project.Id,
            Total = result.Total,
            GeneratedAt = DateTime.UtcNow
        };
        await _budgetRepository.AddAsync(header);
        await _budgetRepository.SaveChangesAsync();

        result.GeneratedAt = header.GeneratedAt;
        return result;
    }

    public async Task<BudgetResult> GetLatestBudgetAsync(int projectId)
    {
        var project = await _projectRepository.GetProjectWithActivitiesAndMaterialsAsync(projectId)
            ?? throw new NotFoundException("Proyecto", projectId);

        var header = await _projectRepository.GetLatestBudgetAsync(projectId)
            ?? throw new NotFoundException(
                $"No hay presupuesto generado para el proyecto {projectId}.");

        // Se recalcula el desglose con los precios y rendimientos actuales,
        // pero se conserva la fecha del último presupuesto generado.
        var result = Calculate(project);
        result.GeneratedAt = header.GeneratedAt;
        return result;
    }

    /// <summary>
    /// Núcleo del cálculo. Por cada cantidad de obra recorre los materiales de
    /// la actividad: cantidadMaterial = cantidadObra × rendimiento;
    /// subtotal = cantidadMaterial × precioUnitario. Acumula por actividad y
    /// consolida los materiales repetidos a través de todo el proyecto.
    /// </summary>
    private static BudgetResult Calculate(Project project)
    {
        var result = new BudgetResult
        {
            ProjectId = project.Id,
            ProjectName = project.Name
        };

        // Diccionario para consolidar materiales repetidos entre actividades.
        var totals = new Dictionary<int, BudgetMaterialTotal>();
        decimal grandTotal = 0m;

        foreach (var pa in project.ProjectActivities)
        {
            var activity = pa.Activity;

            var activityResult = new BudgetActivityResult
            {
                ActivityId = activity.Id,
                ActivityName = activity.Name,
                ChapterName = activity.Chapter?.Name ?? string.Empty,
                Unit = activity.Unit,
                Quantity = pa.Quantity
            };

            decimal activitySubtotal = 0m;

            foreach (var am in activity.ActivityMaterials)
            {
                var material = am.Material;

                var materialQuantity = pa.Quantity * am.Quantity;   // obra × rendimiento
                var lineSubtotal = materialQuantity * material.UnitPrice;

                activityResult.Materials.Add(new BudgetMaterialLine
                {
                    MaterialId = material.Id,
                    MaterialName = material.Name,
                    Unit = material.Unit,
                    Quantity = materialQuantity,
                    UnitPrice = material.UnitPrice,
                    Subtotal = lineSubtotal
                });

                activitySubtotal += lineSubtotal;

                // Consolidado por material.
                if (!totals.TryGetValue(material.Id, out var total))
                {
                    total = new BudgetMaterialTotal
                    {
                        MaterialId = material.Id,
                        MaterialName = material.Name,
                        Unit = material.Unit,
                        UnitPrice = material.UnitPrice
                    };
                    totals[material.Id] = total;
                }
                total.Quantity += materialQuantity;
                total.Subtotal += lineSubtotal;
            }

            activityResult.Subtotal = activitySubtotal;
            grandTotal += activitySubtotal;
            result.Activities.Add(activityResult);
        }

        result.MaterialTotals = totals.Values
            .OrderBy(t => t.MaterialName)
            .ToList();
        result.Total = grandTotal;

        return result;
    }
}
