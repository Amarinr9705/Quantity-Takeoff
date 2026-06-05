namespace ConstruBudget.Domain.Entities;

/// <summary>
/// Tabla intermedia N:M entre Activity y Material CON payload: el rendimiento.
/// PK compuesta (ActivityId, MaterialId). Quantity = cuánto material consume
/// UNA unidad de la actividad (ej: 1 m² de muro consume 13 bloques).
/// </summary>
public class ActivityMaterial
{
    public int ActivityId { get; set; }
    public int MaterialId { get; set; }

    /// <summary>Rendimiento: material consumido por unidad de actividad. Debe ser > 0.</summary>
    public decimal Quantity { get; set; }

    // Navegación
    public Activity Activity { get; set; } = null!;
    public Material Material { get; set; } = null!;
}
