namespace ConstruBudget.API.DTOs.Requests;

public record CreateProjectActivityRequest
{
    public int ProjectId { get; init; }
    public int ActivityId { get; init; }
    public decimal Quantity { get; init; }
    public string? Notes { get; init; }
}

public record UpdateProjectActivityRequest
{
    public decimal Quantity { get; init; }
    public string? Notes { get; init; }
}
