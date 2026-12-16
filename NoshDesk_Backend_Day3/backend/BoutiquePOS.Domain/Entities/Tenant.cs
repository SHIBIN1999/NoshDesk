using BoutiquePOS.Domain.Common;

namespace BoutiquePOS.Domain.Entities;

/// <summary>
/// Business / Tenant. Reused as-is from BoutiquePOS (per Day 1 spec — "Reuse BoutiquePOS Tenant"),
/// extended with NoshDesk business-setup fields (currency, receipt/branding).
/// </summary>
public class Tenant : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    // ── NoshDesk Day 1 additions ────────────────────────────────────────────
    /// <summary>ISO currency code for this business, e.g. "INR". Defaults to INR for NoshDesk.</summary>
    public string Currency { get; set; } = "INR";

    /// <summary>Optional URL/path to the business logo, shown in the branded shell and on receipts.</summary>
    public string? LogoUrl { get; set; }

    /// <summary>Free-text line(s) printed at the foot of POS receipts (address, phone, GST no, etc.).</summary>
    public string? ReceiptFooterText { get; set; }
}
