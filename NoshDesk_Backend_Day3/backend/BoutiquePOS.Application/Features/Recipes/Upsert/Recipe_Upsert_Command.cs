using BoutiquePOS.Application.Common;
using MediatR;

namespace BoutiquePOS.Application.Features.Recipes.Upsert;

/// <summary>
/// Creates the product's first Recipe, or updates its current active version in place.
/// Day 1 scope: no historical versioning yet (Recipe.Version stays 1 and is simply edited) —
/// full version-history-on-change behaviour is a Day 2/3 concern (see KNOWN_GAPS doc), the
/// schema (Recipe.Version / IsActiveVersion) is already in place to support it later.
/// </summary>
public class Recipe_Upsert_Command : IRequest<Result<Recipe_Upsert_Response>>
{
    public Guid ProductId { get; set; }
    public decimal StandardYield { get; set; }
    public decimal PackagingCost { get; set; }
    public decimal LabourHours { get; set; }
    public decimal LabourRate { get; set; }
    public decimal ElectricityHours { get; set; }
    public decimal ElectricityRate { get; set; }
    public decimal OverheadPercent { get; set; }
    public decimal SalesExpensePercent { get; set; }
    public decimal MarketingExpensePercent { get; set; }
    public string? MakingProcess { get; set; }
    public string? Notes { get; set; }
    public List<Recipe_Upsert_ItemCommand> Items { get; set; } = new();
}

public class Recipe_Upsert_ItemCommand
{
    public Guid RawMaterialId { get; set; }
    public decimal QuantityRequired { get; set; }
    public string Unit { get; set; } = string.Empty;
}
