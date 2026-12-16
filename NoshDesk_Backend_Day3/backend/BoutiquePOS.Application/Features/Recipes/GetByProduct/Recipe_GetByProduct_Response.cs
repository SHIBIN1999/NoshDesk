namespace BoutiquePOS.Application.Features.Recipes.GetByProduct;

public class Recipe_GetByProduct_Response
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public int Version { get; set; }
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
    public decimal CalculatedBatchCost { get; set; }
    public decimal CalculatedUnitCost { get; set; }
    public decimal GrossMarginPercent { get; set; }
    public List<Recipe_GetByProduct_ItemResponse> Items { get; set; } = new();
}

public class Recipe_GetByProduct_ItemResponse
{
    public Guid Id { get; set; }
    public Guid RawMaterialId { get; set; }
    public string RawMaterialName { get; set; } = string.Empty;
    public decimal QuantityRequired { get; set; }
    public string Unit { get; set; } = string.Empty;
}
