namespace ConstruBudget.Domain.Entities;

/// <summary>
/// Capítulo de obra (ej: Cimentación, Estructura). Agrupa actividades.
/// </summary>
public class Chapter : AuditBase
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Order { get; set; }

    // Navegación
    public ICollection<Activity> Activities { get; set; } = new List<Activity>();
}
