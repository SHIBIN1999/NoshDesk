using BoutiquePOS.Domain.Common;
using BoutiquePOS.Domain.Entities.Catalog;

namespace BoutiquePOS.Domain.Entities.Inventory;

/// <summary>
/// Represents the current on-hand stock quantity for a single product variant.
/// One row per (TenantId, ProductVariantId). Updated in-place on every stock movement.
/// </summary>
public class InventoryStock : TenantAwareEntity
{
    public Guid ProductVariantId { get; set; }
    public int QuantityOnHand { get; set; }
    public DateTime LastUpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public ProductVariant ProductVariant { get; set; } = null!;
}
