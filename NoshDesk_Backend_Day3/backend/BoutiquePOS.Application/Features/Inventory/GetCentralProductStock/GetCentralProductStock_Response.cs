namespace BoutiquePOS.Application.Features.Inventory.GetCentralProductStock;

public class GetCentralProductStock_Response
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string SellingUnit { get; set; } = string.Empty;

    /// <summary>Sum of ProductionBatch.QuantityAvailable — unallocated stock still sitting
    /// at Central Warehouse.</summary>
    public decimal CentralStock { get; set; }

    /// <summary>Sum of StockAllocationLine.QuantityAtTerminal across every terminal — stock
    /// that has been sent out and not yet sold/returned/wasted.</summary>
    public decimal AllocatedStock { get; set; }

    /// <summary>CentralStock + AllocatedStock — total finished stock in the system,
    /// wherever it currently is.</summary>
    public decimal TotalAvailable { get; set; }

    public bool IsLowStock { get; set; }
    public int BatchCount { get; set; }
    public DateTime? NearestExpiry { get; set; }
}
