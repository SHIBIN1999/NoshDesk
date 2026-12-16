using BoutiquePOS.Domain.Common;
using BoutiquePOS.Domain.Entities.Catalog;
using BoutiquePOS.Domain.Entities.Production;
using BoutiquePOS.Domain.Entities.Terminals;
using BoutiquePOS.Domain.Enums;

namespace BoutiquePOS.Domain.Entities.Inventory;

/// <summary>
/// Immutable audit log of every stock movement — extended (not replaced) on Day 1 to also
/// cover the NoshDesk food-production chain (raw materials, batches, purchase lots,
/// terminals) alongside the original boutique ProductVariant movements.
/// Written once at creation; never updated or deleted.
/// </summary>
public class InventoryLedger : TenantAwareEntity
{
    /// <summary>Nullable as of Day 1: boutique variant-level movements set this; NoshDesk
    /// finished-product movements set ProductId instead.</summary>
    public Guid? ProductVariantId { get; set; }

    /// <summary>NoshDesk finished-Product movements (ProductionOutput, AllocationOut/In, Sale,
    /// TerminalWaste, ReturnToCentral, TransferOut/In, Adjustment) reference the Product directly.</summary>
    public Guid? ProductId { get; set; }

    /// <summary>Raw-material movements (PurchaseReceipt, RawMaterialWaste, ProductionConsumption).</summary>
    public Guid? RawMaterialId { get; set; }

    public MovementType MovementType { get; set; }

    /// <summary>Foreign key to StockEntry.Id / StockAdjustment.Id / ProductionBatch.Id /
    /// PurchaseLot.Id / StockAllocation.Id / Sale.Id, depending on MovementType. Kept as a
    /// loosely-typed Guid (see ReferenceType below) rather than N nullable FKs, matching the
    /// original BoutiquePOS ledger design.</summary>
    public Guid ReferenceId { get; set; }

    /// <summary>Human-readable name of the entity ReferenceId points at (e.g. "ProductionBatch",
    /// "PurchaseLot", "Sale"). Added for NoshDesk so the ledger stays self-describing now that
    /// it spans many more source entity types.</summary>
    public string? ReferenceType { get; set; }

    /// <summary>Which ProductionBatch or PurchaseLot this movement's stock came from/went to,
    /// where applicable — supports batch/lot traceability (Key Business Rule).</summary>
    public Guid? BatchId { get; set; }
    public Guid? PurchaseLotId { get; set; }

    /// <summary>Which Terminal this movement is at/to/from, where applicable
    /// (AllocationOut/In, TerminalWaste, Sale at a channel, TransferOut/In).</summary>
    public Guid? TerminalId { get; set; }

    /// <summary>
    /// NOTE (Day 1 known gap — see docs/KNOWN_GAPS_AND_CLARIFICATIONS.md): kept as <c>int</c>,
    /// unchanged from BoutiquePOS, to avoid a breaking ripple through every existing handler/DTO
    /// that reads these three columns as int (GetInventoryLedger_Response, GetStockMovementSummary,
    /// AdjustStock, CompleteSale, ProcessReturn, ProcessExchange, GoodsReceipt). NoshDesk raw
    /// materials/products can sell by weight (Gram/Ml) which is fractional — moving these to
    /// <c>decimal</c> tenant-wide is flagged as required before Day 2 production/allocation
    /// movements go live, since a batch yield of e.g. 2.5kg cannot be represented as int.
    /// </summary>
    public int QuantityBefore { get; set; }
    public int QuantityChange { get; set; }
    public int QuantityAfter { get; set; }

    /// <summary>Human-readable summary of the movement reason (copied from source record).</summary>
    public string Reason { get; set; } = string.Empty;

    public Guid CreatedByUserId { get; set; }

    public DateTime OccurredAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public ProductVariant? ProductVariant { get; set; }
    public Product? Product { get; set; }
    public RawMaterial? RawMaterial { get; set; }
    public Terminal? Terminal { get; set; }
}
