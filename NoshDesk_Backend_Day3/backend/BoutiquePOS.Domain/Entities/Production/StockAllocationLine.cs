using BoutiquePOS.Domain.Common;

namespace BoutiquePOS.Domain.Entities.Production;

/// <summary>
/// One product-batch line within a StockAllocation. Enforces the core NoshDesk stock
/// invariant (Key Business Rule — "Full allocation reconciliation"):
///
///     QuantityAllocated == QuantitySold + QuantityReturned + QuantityWasted + QuantityAtTerminal
///
/// This invariant is NOT yet enforced by a DB constraint on Day 1 (Postgres CHECK constraints
/// across four mutable columns updated at different times would require a trigger); it is
/// documented here and in NOSHDESK_DATABASE_SCHEMA.md as a Day 2/3 application-layer
/// (and ideally DB trigger) responsibility. See docs/KNOWN_GAPS_AND_CLARIFICATIONS.md.
/// </summary>
public class StockAllocationLine : TenantAwareEntity
{
    public Guid StockAllocationId { get; set; }
    public StockAllocation StockAllocation { get; set; } = null!;

    public Guid ProductionBatchId { get; set; }
    public ProductionBatch ProductionBatch { get; set; } = null!;

    public decimal QuantityAllocated { get; set; }
    public decimal QuantitySold { get; set; }
    public decimal QuantityReturned { get; set; }
    public decimal QuantityWasted { get; set; }

    /// <summary>Derived/maintained figure: QuantityAllocated - Sold - Returned - Wasted.
    /// Stored (not computed) so the terminal's current on-hand count is a simple read.</summary>
    public decimal QuantityAtTerminal { get; set; }
}
