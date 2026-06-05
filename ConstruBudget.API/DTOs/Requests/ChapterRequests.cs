namespace ConstruBudget.API.DTOs.Requests;

public record CreateChapterRequest
{
    public string Name { get; init; } = string.Empty;
    public int Order { get; init; }
}

public record UpdateChapterRequest
{
    public string Name { get; init; } = string.Empty;
    public int Order { get; init; }
}
