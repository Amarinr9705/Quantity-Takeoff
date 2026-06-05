using ConstruBudget.Domain.Enums;

namespace ConstruBudget.API.DTOs.Requests;

public record CreateProjectRequest
{
    public string Name { get; init; } = string.Empty;
    public string? Address { get; init; }
    public ProjectStatus Status { get; init; } = ProjectStatus.Draft;
    public int ClientId { get; init; }
}

public record UpdateProjectRequest
{
    public string Name { get; init; } = string.Empty;
    public string? Address { get; init; }
    public ProjectStatus Status { get; init; }
    public int ClientId { get; init; }
}
