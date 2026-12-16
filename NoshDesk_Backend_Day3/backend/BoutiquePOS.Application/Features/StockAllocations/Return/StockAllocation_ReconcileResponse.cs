namespace BoutiquePOS.Application.Features.StockAllocations.Return;

public class StockAllocation_ReconcileResponse
{
    public Guid StockAllocationLineId { get; set; }
    public decimal QuantityAllocated { get; set; }
    public decimal QuantitySold { get; set; }
    public decimal QuantityReturned { get; set; }
    public decimal QuantityWasted { get; set; }
    public decimal QuantityAtTerminal { get; set; }
    public decimal CentralStockAfter { get; set; }
}
