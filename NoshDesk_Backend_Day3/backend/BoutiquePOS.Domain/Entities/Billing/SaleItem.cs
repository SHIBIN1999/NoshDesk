using BoutiquePOS.Domain.Common;
using BoutiquePOS.Domain.Entities.Catalog;
using BoutiquePOS.Domain.Enums;

namespace BoutiquePOS.Domain.Entities.Billing;

public class SaleItem : TenantAwareEntity
{
    public Guid SaleId { get; set; }

    // ── NoshDesk Day 3 fix ──────────────────────────────────────────────────
    // ProductVariantId was required (non-nullable Guid) since Day 1's SaleItem predates
    // NoshDesk sales entirely — every boutique sale line always has a real variant. NoshDesk
    // sale lines sell a Product directly (no variant concept), and until now had no FK to
    // fall back on at all: ProductionBatchId only covers FreshlyMade items sold from a
    // batch, leaving Standard/SupplyItem NoshDesk sales with no way to record what was sold.
    // ProductVariantId is now nullable (boutique sales still always set it) and ProductId is
    // added alongside it, mirroring the same nullable-FK pattern already used on
    // InventoryLedger since Day 1.
    public Guid? ProductVariantId { get; set; }
    public Guid? ProductId { get; set; }

    public int Quantity { get; set; }

    /// <summary>Snapshot of ProductVariant.SellingPrice (boutique) or Product.SellingPrice
    /// (NoshDesk) at the moment of sale. Zero for Gift/Sample lines even though CostSnapshot
    /// still records the real cost — "gifts and samples still cost money."</summary>
    public decimal UnitPrice { get; set; }

    public DiscountType? LineDiscountType { get; set; }
    public decimal? LineDiscountValue { get; set; }
    public decimal LineDiscountAmount { get; set; }

    /// <summary>Snapshot of Product.GstRate at the moment of sale. Zero for NoshDesk sales,
    /// which don't apply GST calculation in the Day 3 MVP.</summary>
    public decimal GstRate { get; set; }

    /// <summary>After line discount AND proportionally-allocated invoice discount.</summary>
    public decimal TaxableAmount { get; set; }
    public decimal GstAmount { get; set; }
    public decimal LineTotal { get; set; }

    public Sale Sale { get; set; } = null!;
    public ProductVariant? ProductVariant { get; set; }
    public Product? Product { get; set; }

    // ── NoshDesk Day 1 additions ────────────────────────────────────────────
    /// <summary>Which ProductionBatch this line's stock was drawn from, where the line sells
    /// a NoshDesk FreshlyMade product. Nullable — boutique variant sales and Standard/SupplyItem
    /// NoshDesk products (no batch) leave this unset. Supports batch traceability.</summary>
    public Guid? ProductionBatchId { get; set; }

    public bool IsGift { get; set; } = false;
    public bool IsSample { get; set; } = false;

    /// <summary>Snapshot of unit cost at time of sale (from ProductionBatch.UnitCostSnapshot or
    /// Product.ManualCost). Gifts/samples still record a real CostSnapshot even though
    /// UnitPrice is 0 — "gifts and samples still cost money" business rule.</summary>
    public decimal? CostSnapshot { get; set; }
}
