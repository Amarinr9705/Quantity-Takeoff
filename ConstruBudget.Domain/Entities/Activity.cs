using ConstruBudget.Domain.Enums;

namespace ConstruBudget.Domain.Entities;

/// <summary>
/// Actividad predefinida de construcción (ej: "Muro en bloque").
/// Pertenece a un capítulo y consume materiales según un rendimiento.
/// </summary>
public class Activity : AuditBase
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    /// <summary>Cómo se mide la actividad (m², ml, und...).</summary>
    public UnitType Unit { get; set; }

    public int ChapterId { get; set; }

    // Navegación
    public Chapter Chapter { get; set; } = null!;
    public ICollection<ActivityMaterial> ActivityMaterials { get; set; } = new List<ActivityMaterial>();
    public ICollection<ProjectActivity> ProjectActivities { get; set; } = new List<ProjectActivity>();
}
