using BoutiquePOS.Domain.Common;
using BoutiquePOS.Domain.Enums;

namespace BoutiquePOS.Domain.Entities.Catalog;

/// <summary>
/// Sellable product. Adapted from BoutiquePOS Product/ProductVariant for the NoshDesk
/// food-production domain (Day 1). Boutique/fashion fields (ProductCode as SKU, HsnCode,
/// GstRate, Brand, Variants) are retained — they still work internally and GST/HSN remain
/// valid for a food business in India — but the NoshDesk UI surfaces NoshDesk-specific
/// fields (ProductType, SellingUnit, SellingPrice, expiry) instead of boutique terminology.
/// </summary>
public class Product : TenantAwareEntity
{
    public string Name { get; set; } = string.Empty;
    public string ProductCode { get; set; } = string.Empty;
    public Guid CategoryId { get; set; }
    public Guid? BrandId { get; set; }
    public string? Description { get; set; }
    public string? HsnCode { get; set; }

    /// <summary>
    /// GST percentage applied to this product's line items at billing time (e.g. 5, 12, 18).
    /// Added in Phase 3 (Module 3.4 — GST Calculation). Defaults to 0 so existing
    /// Phase 1/2 products remain valid until an owner sets a real rate.
    /// </summary>
    public decimal GstRate { get; set; } = 0m;

    public bool IsActive { get; set; } = true;

    // Navigation properties
    public Category Category { get; set; } = null!;
    public Brand? Brand { get; set; }
    public ICollection<ProductVariant> Variants { get; set; } = new List<ProductVariant>();

    // ── NoshDesk Day 1 additions ────────────────────────────────────────────
    /// <summary>Standard (bought-in), FreshlyMade (recipe/batch produced) or SupplyItem.</summary>
    public ProductType ProductType { get; set; } = ProductType.Standard;

    /// <summary>Unit this product is sold in at POS: Piece / Gram / Ml / Plate.</summary>
    public SellingUnit SellingUnit { get; set; } = SellingUnit.Piece;

    /// <summary>Current list selling price. For FreshlyMade products this is normally
    /// derived from the active Recipe's CalculatedUnitCost + margin, but is stored here
    /// as the actual billable price so POS never needs to join Recipe at sale time.</summary>
    public decimal SellingPrice { get; set; } = 0m;

    /// <summary>Manually entered cost for Standard/SupplyItem products that have no Recipe.
    /// Ignored (informational only) for FreshlyMade products, which cost from their Recipe.</summary>
    public decimal? ManualCost { get; set; }

    /// <summary>Net weight/volume of one sellable unit, in the SellingUnit's measure (e.g. grams).</summary>
    public decimal? NetWeight { get; set; }

    /// <summary>Reorder / low-stock alert threshold for this finished product at Central Warehouse.</summary>
    public decimal LowStockThreshold { get; set; } = 0m;

    /// <summary>Whether this product carries an expiry date once produced/received.</summary>
    public bool HasExpiry { get; set; } = false;

    /// <summary>Default shelf life in days, used to compute ProductionBatch.ExpiryDate when HasExpiry is true.</summary>
    public int? DefaultShelfLifeDays { get; set; }

    public string? ImageUrl { get; set; }

    // Navigation — NoshDesk
    public ICollection<BoutiquePOS.Domain.Entities.Production.Recipe> Recipes { get; set; }
        = new List<BoutiquePOS.Domain.Entities.Production.Recipe>();
}
