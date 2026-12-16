using BoutiquePOS.Domain.Common;
using BoutiquePOS.Domain.Entities.Terminals;

namespace BoutiquePOS.Domain.Entities.Production;

/// <summary>
/// A single "send stock from Central Warehouse to a Terminal/channel" event. Header for one
/// or more StockAllocationLine rows. Full allocate/return/waste UI is Day 2/3; the Day 1
/// schema exists so ProductionBatch -> Terminal stock movement can be modelled end to end.
/// </summary>
public class StockAllocation : TenantAwareEntity
{
    public Guid TerminalId { get; set; }
    public Terminal Terminal { get; set; } = null!;

    public DateTime AllocatedAt { get; set; } = DateTime.UtcNow;
    public Guid AllocatedByUserId { get; set; }

    public string? Notes { get; set; }

    // Navigation
    public ICollection<StockAllocationLine> Lines { get; set; } = new List<StockAllocationLine>();
}
