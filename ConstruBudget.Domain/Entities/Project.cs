using ConstruBudget.Domain.Enums;

namespace ConstruBudget.Domain.Entities;

/// <summary>
/// Proyecto de construcción de un cliente. Contiene las cantidades de obra
/// (ProjectActivity) y los presupuestos generados (Budget).
/// </summary>
public class Project
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
    public ProjectStatus Status { get; set; } = ProjectStatus.Draft;
    public DateTime CreatedAt { get; set; }

    public int ClientId { get; set; }

    // Navegación
    public Client Client { get; set; } = null!;
    public ICollection<ProjectActivity> ProjectActivities { get; set; } = new List<ProjectActivity>();
    public ICollection<Budget> Budgets { get; set; } = new List<Budget>();
}
