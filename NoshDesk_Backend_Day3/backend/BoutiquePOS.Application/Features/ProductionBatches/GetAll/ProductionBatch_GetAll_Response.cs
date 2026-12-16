namespace BoutiquePOS.Application.Features.ProductionBatches.GetAll;

public class ProductionBatch_GetAll_Response
{
    public Guid Id { get; set; }
    public string BatchCode { get; set; } = string.Empty;
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal ActualYield { get; set; }
    public decimal QuantityAvailable { get; set; }
    public DateTime ManufactureDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public decimal UnitCostSnapshot { get; set; }
    public decimal TotalBatchCost { get; set; }
    public string Status { get; set; } = string.Empty;
}
