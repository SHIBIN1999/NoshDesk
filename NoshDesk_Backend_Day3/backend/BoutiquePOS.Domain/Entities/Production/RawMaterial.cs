using BoutiquePOS.Domain.Common;

namespace BoutiquePOS.Domain.Entities.Production;

/// <summary>
/// A raw material used in Recipes and tracked via PurchaseLots.
/// Stock is NEVER an editable number on this entity — it is always derived by summing
/// PurchaseLotItem.QuantityRemaining across all lots for this material (see
/// docs/NOSHDESK_DATABASE_SCHEMA.md, "Stock ledger strategy").
/// </summary>
public class RawMaterial : TenantAwareEntity
{
    public string Name { get; set; } = string.Empty;

    /// <summary>Free-text grouping label (e.g. "Nuts", "Packaging"). Kept as a simple string
    /// for Day 1 rather than a full reference-data table — see KNOWN_GAPS_AND_CLARIFICATIONS.md.</summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>Base unit of measure this material is tracked in (e.g. "g", "kg", "pcs").</summary>
    public string Unit { get; set; } = string.Empty;

    public decimal ReorderLevel { get; set; } = 0m;

    public bool IsActive { get; set; } = true;

    // Navigation
    public ICollection<PurchaseLotItem> PurchaseLotItems { get; set; } = new List<PurchaseLotItem>();
    public ICollection<RecipeItem> RecipeItems { get; set; } = new List<RecipeItem>();
}
