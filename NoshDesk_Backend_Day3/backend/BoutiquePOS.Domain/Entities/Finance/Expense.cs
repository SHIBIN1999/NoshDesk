using BoutiquePOS.Domain.Common;
using BoutiquePOS.Domain.Entities.Terminals;
using BoutiquePOS.Domain.Enums;

namespace BoutiquePOS.Domain.Entities.Finance;

/// <summary>
/// A logged operating expense. Note the "Raw-material purchases are not expenses" business
/// rule (Feature Catalogue) — PurchaseLot spend is deliberately NOT modelled here; only true
/// operating spend (rent, fuel, wages, ad spend, etc.) becomes an Expense row.
/// </summary>
public class Expense : TenantAwareEntity
{
    public Guid? TerminalId { get; set; }
    public Terminal? Terminal { get; set; }

    public ExpenseScope Scope { get; set; } = ExpenseScope.Common;

    /// <summary>Free-text category label (e.g. "Rent", "Fuel", "Packaging Supplies"). Kept as a
    /// simple string for Day 1 — see docs/KNOWN_GAPS_AND_CLARIFICATIONS.md re: Reference List
    /// governance (Board-managed dropdown lists are a Day 2/3 concern).</summary>
    public string Category { get; set; } = string.Empty;

    public decimal Amount { get; set; }
    public DateTime ExpenseDate { get; set; } = DateTime.UtcNow;

    /// <summary>Free-text funding source, e.g. "Owner - Cash", "Company - Bank". Selecting a
    /// person's name here is what creates a Day 2/3 Reimbursement Claim liability
    /// ("Paid By creates liability" business rule) — not yet wired to that workflow on Day 1.</summary>
    public string? PaidBy { get; set; }

    public string? Notes { get; set; }

    public ExpenseClassification Classification { get; set; } = ExpenseClassification.Opex;

    public Guid CreatedByUserId { get; set; }
}
