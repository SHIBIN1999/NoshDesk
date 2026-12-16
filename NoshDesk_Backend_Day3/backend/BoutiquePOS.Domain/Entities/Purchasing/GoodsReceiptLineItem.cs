using BoutiquePOS.Domain.Common;

namespace BoutiquePOS.Domain.Entities.Purchasing;

/// <summary>
/// Phase 9 — Records the quantity and actual cost actually received against a single
/// PurchaseOrderLineItem. Each row here produces exactly one InventoryLedger entry
/// (MovementType.GoodsReceipt) at posting time.
/// </summary>
public class GoodsReceiptLineItem : TenantAwareEntity
{
    public Guid GoodsReceiptId { get; set; }

    public Guid PurchaseOrderLineItemId { get; set; }

    /// <summary>Quantity actually received. Must be greater than zero and cannot exceed the pending quantity.</summary>
    public int ReceivedQuantity { get; set; }

    /// <summary>Actual cost price per unit as received (may differ from ExpectedCostPrice — drives cost variance).</summary>
    public decimal ActualCostPrice { get; set; }

    public string? QualityRemarks { get; set; }

    // Navigation
    public GoodsReceipt GoodsReceipt { get; set; } = null!;
    public PurchaseOrderLineItem PurchaseOrderLineItem { get; set; } = null!;
}
