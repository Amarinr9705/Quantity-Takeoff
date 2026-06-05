using ConstruBudget.Domain.Enums;

namespace ConstruBudget.API.DTOs.Responses;

public record ChapterResponse(int Id, string Name, int Order);

public record ActivityResponse(
    int Id,
    string Name,
    UnitType Unit,
    int ChapterId,
    string ChapterName);

public record MaterialResponse(
    int Id,
    string Name,
    UnitType Unit,
    MaterialCategory Category,
    decimal UnitPrice);

public record ClientResponse(
    int Id,
    string Name,
    string? Phone,
    string? Email);

public record ProjectResponse(
    int Id,
    string Name,
    string? Address,
    ProjectStatus Status,
    DateTime CreatedAt,
    int ClientId,
    string ClientName);

public record ProjectActivityResponse(
    int Id,
    int ProjectId,
    int ActivityId,
    string ActivityName,
    UnitType Unit,
    string ChapterName,
    decimal Quantity,
    string? Notes);

/// <summary>Cabecera de presupuesto persistida (lo que se guarda en BD).</summary>
public record BudgetHeaderResponse(
    int Id,
    int ProjectId,
    decimal Total,
    DateTime GeneratedAt);
