using ConstruBudget.Domain.Enums;

namespace ConstruBudget.API.DTOs.Requests;

public record CreateActivityRequest
{
    public string Name { get; init; } = string.Empty;
    public UnitType Unit { get; init; }
    public int ChapterId { get; init; }
}

public record UpdateActivityRequest
{
    public string Name { get; init; } = string.Empty;
    public UnitType Unit { get; init; }
    public int ChapterId { get; init; }
}
