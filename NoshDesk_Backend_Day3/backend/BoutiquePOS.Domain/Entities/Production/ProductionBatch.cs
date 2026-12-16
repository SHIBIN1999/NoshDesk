using BoutiquePOS.Domain.Common;
using BoutiquePOS.Domain.Entities.Catalog;
using BoutiquePOS.Domain.Enums;

namespace BoutiquePOS.Domain.Entities.Production;

/// <summary>
/// One production run of a FreshlyMade (or SupplyItem) Product. The source of finished
/// stock at Central Warehouse — see Feature Catalogue Data Model: "Batch ... source of
/// finished stock." Consumes RawMaterial via ProductionConsumption ledger movements and
/// produces finished Product stock via a ProductionOutput ledger movement.
/// </summary>
public class ProductionBatch : TenantAwareEntity
{
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;

    /// <summary>Human-readable batch code, e.g. "EB-20260810-01". Unique per tenant.</summary>
    public string BatchCode { get; set; } = string.Empty;

    public Guid? RecipeId { get; set; }
    public Recipe? Recipe { get; set; }

    public decimal ActualYield { get; set; }

    public DateTime ManufactureDate { get; set; } = DateTime.UtcNow;
    public DateTime? ExpiryDate { get; set; }

    /// <summary>Snapshot of the per-unit cost at the moment this batch was produced (from the
    /// Recipe's CalculatedUnitCost, or a manual override). Sale lines reference this via
    /// SaleItem.CostSnapshot so historical margin never drifts when recipe costs change later.</summary>
    public decimal UnitCostSnapshot { get; set; }

    public decimal TotalBatchCost { get; set; }

    public Guid? ProducedByUserId { get; set; }

    public string? Notes { get; set; }

    /// <summary>Remaining un-allocated/un-sold quantity of this batch at Central Warehouse.
    /// Decremented as stock is allocated out to terminals (AllocationOut) or sold directly
    /// from Central (Sale). This is the authoritative "how much of this batch is left" figure;
    /// StockAllocationLine tracks where allocated units have gone.</summary>
    public decimal QuantityAvailable { get; set; }

    public ProductionBatchStatus Status { get; set; } = ProductionBatchStatus.InProduction;

    // Navigation
    public ICollection<StockAllocation> Allocations { get; set; } = new List<StockAllocation>();
}
