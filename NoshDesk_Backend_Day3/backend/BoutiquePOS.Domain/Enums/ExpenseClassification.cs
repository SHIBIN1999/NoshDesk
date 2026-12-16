namespace BoutiquePOS.Domain.Enums;

/// <summary>
/// COGS = cost of the specific goods sold; OPEX = general operating expense.
/// See docs/NOSHDESK_DATABASE_SCHEMA.md — "Raw-material purchases are not expenses"
/// business rule (Feature Catalogue, Key Business Rules sheet): PurchaseLot spend is
/// NOT an Expense record; only true operating spend (rent, fuel, wages, etc.) is.
/// </summary>
public enum ExpenseClassification
{
    Cogs,
    Opex
}
