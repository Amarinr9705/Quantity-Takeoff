using ConstruBudget.Domain.Enums;

namespace ConstruBudget.Domain.Models;

/// <summary>
/// Resultado del cálculo de un presupuesto. Es un MODELO DE DOMINIO (no un DTO):
/// el dominio dicta la forma del resultado y la capa API lo mapea a su DTO de
/// respuesta. Contiene el desglose por actividad y un consolidado por material.
/// </summary>
public class BudgetResult
{
    public int ProjectId { get; set; }
    public string ProjectName { get; set; } = string.Empty;
    public DateTime GeneratedAt { get; set; }
    public decimal Total { get; set; }

    /// <summary>Desglose detallado por cada actividad del proyecto.</summary>
    public List<BudgetActivityResult> Activities { get; set; } = new();

    /// <summary>Consolidado de materiales (sumados a través de todas las actividades).</summary>
    public List<BudgetMaterialTotal> MaterialTotals { get; set; } = new();
}

/// <summary>Línea de presupuesto a nivel de actividad, con sus materiales.</summary>
public class BudgetActivityResult
{
    public int ActivityId { get; set; }
    public string ActivityName { get; set; } = string.Empty;
    public string ChapterName { get; set; } = string.Empty;
    public UnitType Unit { get; set; }

    /// <summary>Cantidad de obra de la actividad en el proyecto.</summary>
    public decimal Quantity { get; set; }

    /// <summary>Suma de los subtotales de los materiales de esta actividad.</summary>
    public decimal Subtotal { get; set; }

    public List<BudgetMaterialLine> Materials { get; set; } = new();
}

/// <summary>Línea de material dentro de una actividad.</summary>
public class BudgetMaterialLine
{
    public int MaterialId { get; set; }
    public string MaterialName { get; set; } = string.Empty;
    public UnitType Unit { get; set; }

    /// <summary>Cantidad de material calculada (cantidad de obra × rendimiento).</summary>
    public decimal Quantity { get; set; }

    public decimal UnitPrice { get; set; }
    public decimal Subtotal { get; set; }
}

/// <summary>Total consolidado de un material en todo el proyecto.</summary>
public class BudgetMaterialTotal
{
    public int MaterialId { get; set; }
    public string MaterialName { get; set; } = string.Empty;
    public UnitType Unit { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Subtotal { get; set; }
}
