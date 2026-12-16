namespace BoutiquePOS.Application.Features.Recipes.Upsert;

public class Recipe_Upsert_Response
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public decimal CalculatedBatchCost { get; set; }
    public decimal CalculatedUnitCost { get; set; }
    public decimal GrossMarginPercent { get; set; }
}
