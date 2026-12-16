using BoutiquePOS.Domain.Common;

namespace BoutiquePOS.Domain.Entities.Returns;

/// <summary>
/// One line item within a SaleReturn.
/// References the original SaleItem so quantity limits can be enforced
/// (return quantity must not exceed sold quantity minus already-returned quantity).
/// Phase 5.
/// </summary>
public class SaleReturnItem : TenantAwareEntity
{
    public Guid SaleReturnId { get; set; }

    /// <summary>The specific SaleItem being returned. Used to validate quantity limits.</summary>
    public Guid OriginalSaleItemId { get; set; }

    /// <summary>Snapshot — denormalised for ledger readability without joins.</summary>
    public Guid ProductVariantId { get; set; }

    public int ReturnQuantity { get; set; }

    /// <summary>Snapshot of SaleItem.UnitPrice at the time of original sale.</summary>
    public decimal UnitPrice { get; set; }

    /// <summary>ReturnQuantity × UnitPrice (no re-calculation of discounts or GST).</summary>
    public decimal LineTotal { get; set; }

    // Navigation
    public SaleReturn SaleReturn { get; set; } = null!;
    public Billing.SaleItem OriginalSaleItem { get; set; } = null!;
}
