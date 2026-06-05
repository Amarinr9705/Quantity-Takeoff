using ConstruBudget.Domain.Enums;

namespace ConstruBudget.API.DTOs.Requests;

public record CreateMaterialRequest
{
    public string Name { get; init; } = string.Empty;
    public UnitType Unit { get; init; }
    public MaterialCategory Category { get; init; }
    public decimal UnitPrice { get; init; }
}

public record UpdateMaterialRequest
{
    public string Name { get; init; } = string.Empty;
    public UnitType Unit { get; init; }
    public MaterialCategory Category { get; init; }
    public decimal UnitPrice { get; init; }
}

/// <summary>Actualización solo del precio (caso de uso frecuente).</summary>
public record UpdatePriceRequest
{
    public decimal UnitPrice { get; init; }
}
