namespace ConstruBudget.Domain.Entities;

/// <summary>
/// Cabecera del presupuesto generado para un proyecto. Solo se persiste el
/// total "congelado" y la fecha; el desglose por material se recalcula al
/// consultar y se devuelve en un modelo de resultado (no se guarda en BD).
/// </summary>
public class Budget
{
    public int Id { get; set; }

    public int ProjectId { get; set; }

    /// <summary>Total calculado al momento de generar el presupuesto.</summary>
    public decimal Total { get; set; }

    public DateTime GeneratedAt { get; set; }

    // Navegación
    public Project Project { get; set; } = null!;
}
