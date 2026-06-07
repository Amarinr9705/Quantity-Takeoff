namespace ConstruBudget.Domain.Entities;

/// <summary>
/// Cantidad de obra de una actividad dentro de un proyecto
/// (ej: 85 m² de "Muro en bloque" en el proyecto X).
/// </summary>
public class ProjectActivity : AuditBase
{
    public int Id { get; set; }

    public int ProjectId { get; set; }
    public int ActivityId { get; set; }

    /// <summary>Cantidad de obra a ejecutar. Debe ser > 0.</summary>
    public decimal Quantity { get; set; }

    public string? Notes { get; set; }

    // Navegación
    public Project Project { get; set; } = null!;
    public Activity Activity { get; set; } = null!;
}
