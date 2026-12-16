using BoutiquePOS.Domain.Common;
using BoutiquePOS.Domain.Entities.Supplier;

namespace BoutiquePOS.Domain.Entities.Production;

/// <summary>
/// A single "Record Purchase" event: one invoice/delivery from a vendor, covering one or
/// more raw materials. This is the NoshDesk-facing purchasing flow (Day 1 spec: "the
/// user-facing NoshDesk flow must eventually be 'Record Purchase', not a fashion-retail
/// purchasing workflow"). Internally it is modelled after — but is a distinct entity
/// from — the BoutiquePOS PurchaseOrder/GoodsReceipt pair (see NOSHDESK_ENTITY_MAPPING.md).
/// </summary>
public class PurchaseLot : TenantAwareEntity
{
    public Guid SupplierId { get; set; }
    public BoutiquePOS.Domain.Entities.Supplier.Supplier Supplier { get; set; } = null!;

    public DateTime PurchaseDate { get; set; } = DateTime.UtcNow;
    public string? InvoiceNumber { get; set; }

    public decimal TaxAmount { get; set; }
    public decimal DeliveryCharge { get; set; }

    /// <summary>Free-text description of funding source (e.g. "Owner - Cash", "Company - Bank").
    /// Feeds the Day 2/3 Reimbursement Claim logic ("Paid By creates liability" business rule) —
    /// stored as a plain string on Day 1, not yet linked to a reimbursement workflow.</summary>
    public string? PaidBy { get; set; }

    /// <summary>Sum of all line LineAmounts + TaxAmount + DeliveryCharge. Stored (not computed)
    /// so historical purchase totals never drift if line items are corrected later.</summary>
    public decimal TotalAmount { get; set; }

    public Guid CreatedByUserId { get; set; }

    // Navigation
    public ICollection<PurchaseLotItem> Items { get; set; } = new List<PurchaseLotItem>();
}
