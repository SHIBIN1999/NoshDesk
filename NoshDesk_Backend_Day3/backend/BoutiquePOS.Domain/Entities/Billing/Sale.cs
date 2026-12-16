using BoutiquePOS.Domain.Common;
using BoutiquePOS.Domain.Entities.Terminals;
using BoutiquePOS.Domain.Enums;

namespace BoutiquePOS.Domain.Entities.Billing;

/// <summary>
/// The finalized billing transaction. Created only by CompleteSale_Handler,
/// always together with its SaleItems, Payment, and Invoice in one atomic save.
/// There is no "draft" or "in progress" Sale — the cart lives entirely client-side
/// until the cashier submits it here.
/// Phase 4: CustomerId nullable FK added. CustomerReference retained for walk-in backwards compat.
/// </summary>
public class Sale : TenantAwareEntity
{
    public Guid CashierUserId { get; set; }

    // Phase 4 — optional link to a Customer profile
    public Guid? CustomerId { get; set; }
    public Customer.Customer? Customer { get; set; }

    /// <summary>Free-text reference (e.g. phone number) for walk-in customers. Retained from Phase 3.</summary>
    public string? CustomerReference { get; set; }

    public decimal SubTotal { get; set; }
    public decimal ItemDiscountTotal { get; set; }
    public DiscountType? InvoiceDiscountType { get; set; }
    public decimal? InvoiceDiscountValue { get; set; }
    public decimal InvoiceDiscountAmount { get; set; }
    public decimal TaxableTotal { get; set; }
    public decimal GstTotal { get; set; }
    public decimal GrandTotal { get; set; }

    public ICollection<SaleItem> Items { get; set; } = new List<SaleItem>();
    public Payment? Payment { get; set; }
    public Invoice? Invoice { get; set; }

    // ── NoshDesk Day 1 additions ────────────────────────────────────────────
    /// <summary>Which Terminal/channel this sale was made at. Nullable on Day 1 so existing
    /// boutique sales (and any sale recorded before terminal selection is wired into the POS
    /// UI on Day 3) remain valid.</summary>
    public Guid? TerminalId { get; set; }
    public Terminal? Terminal { get; set; }

    /// <summary>Alias for CashierUserId under the NoshDesk "Seller" terminology. Both fields
    /// are kept in sync by CompleteSale_Handler going forward rather than renaming
    /// CashierUserId everywhere it's referenced (SalesController, reports, receipts).</summary>
    public Guid? SellerUserId { get; set; }

    public SaleMode SaleMode { get; set; } = SaleMode.PaidNow;
    public int? CreditDays { get; set; }
    public DateTime? DueDate { get; set; }

    public decimal DeliveryCharge { get; set; }
    public decimal ExtraCharge { get; set; }

    public SaleStatus Status { get; set; } = SaleStatus.Completed;
}
