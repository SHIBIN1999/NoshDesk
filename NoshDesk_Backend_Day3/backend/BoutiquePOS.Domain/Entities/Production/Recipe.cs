using BoutiquePOS.Domain.Common;
using BoutiquePOS.Domain.Entities.Catalog;

namespace BoutiquePOS.Domain.Entities.Production;

/// <summary>
/// Bill-of-materials + cost model for a FreshlyMade Product. A product can have zero,
/// one active recipe, and (later — Day 2/3) multiple historical versions kept for
/// "historical cost" traceability (Feature Catalogue Key Business Rule: past sales use
/// the cost effective on the sale date; current cost changes must not rewrite history).
/// </summary>
public class Recipe : TenantAwareEntity
{
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;

    /// <summary>Monotonically increasing version number per product. Version 1 on first save.</summary>
    public int Version { get; set; } = 1;

    /// <summary>Only one Recipe per Product may have IsActiveVersion = true at a time.</summary>
    public bool IsActiveVersion { get; set; } = true;

    /// <summary>Expected output quantity from one production run, in the product's SellingUnit.</summary>
    public decimal StandardYield { get; set; }

    public decimal PackagingCost { get; set; }
    public decimal LabourHours { get; set; }
    public decimal LabourRate { get; set; }
    public decimal ElectricityHours { get; set; }
    public decimal ElectricityRate { get; set; }
    public decimal OverheadPercent { get; set; }
    public decimal SalesExpensePercent { get; set; }
    public decimal MarketingExpensePercent { get; set; }

    public string? MakingProcess { get; set; }
    public string? Notes { get; set; }

    /// <summary>Sum of raw-material cost (landed unit cost x quantity) + packaging + labour +
    /// electricity for one StandardYield batch. Recalculated whenever the recipe or a
    /// contributing raw-material's landed cost changes. Full calculation engine lands Day 2;
    /// on Day 1 this may be 0 until the Day 2 costing engine runs.</summary>
    public decimal CalculatedBatchCost { get; set; }

    /// <summary>CalculatedBatchCost / StandardYield.</summary>
    public decimal CalculatedUnitCost { get; set; }

    /// <summary>(Product.SellingPrice - CalculatedUnitCost) / Product.SellingPrice * 100.</summary>
    public decimal GrossMarginPercent { get; set; }

    // Navigation
    public ICollection<RecipeItem> Items { get; set; } = new List<RecipeItem>();
}
