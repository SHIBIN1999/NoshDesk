namespace BoutiquePOS.Application.Features.StockAllocations.GetAll;

public class StockAllocation_GetAll_Response
{
    public Guid StockAllocationLineId { get; set; }
    public Guid TerminalId { get; set; }
    public string TerminalName { get; set; } = string.Empty;
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public Guid ProductionBatchId { get; set; }
    public string BatchCode { get; set; } = string.Empty;
    public DateTime AllocatedAt { get; set; }
    public decimal QuantityAllocated { get; set; }
    public decimal QuantitySold { get; set; }
    public decimal QuantityReturned { get; set; }
    public decimal QuantityWasted { get; set; }
    public decimal QuantityAtTerminal { get; set; }
    /// <summary>True when Sold+Returned+Wasted+AtTerminal == Allocated (should always be
    /// true; surfaced so a UI can flag it visibly if it's ever not).</summary>
    public bool IsReconciled { get; set; }
}
