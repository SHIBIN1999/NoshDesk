namespace BoutiquePOS.Application.Features.ProductionBatches.Create;

public class ProductionBatch_Create_Response
{
    public Guid Id { get; set; }
    public string BatchCode { get; set; } = string.Empty;
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal ActualYield { get; set; }
    public DateTime ManufactureDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public decimal UnitCostSnapshot { get; set; }
    public decimal TotalBatchCost { get; set; }
    public decimal CentralStockBefore { get; set; }
    public decimal CentralStockAfter { get; set; }
    public List<ProductionBatch_Create_ConsumptionResponse> Consumption { get; set; } = new();
}

public class ProductionBatch_Create_ConsumptionResponse
{
    public Guid RawMaterialId { get; set; }
    public string RawMaterialName { get; set; } = string.Empty;
    public decimal QuantityConsumed { get; set; }
    public string Unit { get; set; } = string.Empty;
    public decimal StockBefore { get; set; }
    public decimal StockAfter { get; set; }
}
