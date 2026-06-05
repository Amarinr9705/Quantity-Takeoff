using ConstruBudget.Domain.Enums;

namespace ConstruBudget.API.DTOs.Responses;

/// <summary>
/// Desglose completo del presupuesto que devuelve la API. Se mapea desde el
/// modelo de dominio BudgetResult con AutoMapper.
/// </summary>
public record BudgetResultDto(
    int ProjectId,
    string ProjectName,
    DateTime GeneratedAt,
    decimal Total,
    List<BudgetActivityDto> Activities,
    List<BudgetMaterialTotalDto> MaterialTotals);

public record BudgetActivityDto(
    int ActivityId,
    string ActivityName,
    string ChapterName,
    UnitType Unit,
    decimal Quantity,
    decimal Subtotal,
    List<BudgetMaterialLineDto> Materials);

public record BudgetMaterialLineDto(
    int MaterialId,
    string MaterialName,
    UnitType Unit,
    decimal Quantity,
    decimal UnitPrice,
    decimal Subtotal);

public record BudgetMaterialTotalDto(
    int MaterialId,
    string MaterialName,
    UnitType Unit,
    decimal Quantity,
    decimal UnitPrice,
    decimal Subtotal);
