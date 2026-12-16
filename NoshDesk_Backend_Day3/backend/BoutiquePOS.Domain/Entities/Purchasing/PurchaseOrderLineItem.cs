using BoutiquePOS.Domain.Common;
using BoutiquePOS.Domain.Entities.Catalog;

namespace BoutiquePOS.Domain.Entities.Purchasing;

/// <summary>
/// Phase 9 — A single product/variant line on a purchase order.
/// Ordered quantity and expected cost are fixed at PO creation/edit (Draft only).
/// Received quantity is derived from GoodsReceiptLineItem rows, never stored here.
/// </summary>
public class PurchaseOrderLineItem : TenantAwareEntity
{
    public Guid PurchaseOrderId { get; set; }

    public Guid ProductVariantId { get; set; }

    /// <summary>Quantity ordered. Must be greater than zero.</summary>
    public int OrderedQuantity { get; set; }

    /// <summary>Expected cost price per unit, agreed with the supplier at order time.</summary>
    public decimal ExpectedCostPrice { get; set; }

    /// <summary>Optional per-line expected delivery date; falls back to the PO-level date when not set.</summary>
    public DateOnly? ExpectedDeliveryDate { get; set; }

    /// <summary>OrderedQuantity x ExpectedCostPrice, snapshotted at creation/update.</summary>
    public decimal LineTotal { get; set; }

    // Navigation
    public PurchaseOrder PurchaseOrder { get; set; } = null!;
    public ProductVariant ProductVariant { get; set; } = null!;
    public ICollection<GoodsReceiptLineItem> GoodsReceiptLineItems { get; set; } = new List<GoodsReceiptLineItem>();
}
