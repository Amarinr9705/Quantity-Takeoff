using ConstruBudget.Domain.Enums;

namespace ConstruBudget.Domain.Entities;

/// <summary>
/// Material de construcción con su precio unitario (editable desde la UI).
/// </summary>
public class Material : AuditBase
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    /// <summary>Cómo se vende el material (bulto, m3, kg...).</summary>
    public UnitType Unit { get; set; }

    public MaterialCategory Category { get; set; }

    /// <summary>Precio por unidad de venta (COP). No puede ser negativo.</summary>
    public decimal UnitPrice { get; set; }

    // Navegación
    public ICollection<ActivityMaterial> ActivityMaterials { get; set; } = new List<ActivityMaterial>();
}
