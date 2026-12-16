namespace BoutiquePOS.Application.Features.StockAllocations.Allocate;

public class StockAllocation_Allocate_Response
{
    public Guid StockAllocationLineId { get; set; }
    public string TerminalName { get; set; } = string.Empty;
    public string BatchCode { get; set; } = string.Empty;
    public decimal QuantityAllocated { get; set; }
    public decimal CentralStockBefore { get; set; }
    public decimal CentralStockAfter { get; set; }
    public decimal TerminalStockAfter { get; set; }
}
