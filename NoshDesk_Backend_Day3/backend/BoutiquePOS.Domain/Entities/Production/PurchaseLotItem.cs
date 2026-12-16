using BoutiquePOS.Domain.Common;

namespace BoutiquePOS.Domain.Entities.Production;

/// <summary>
/// One raw-material line within a PurchaseLot. QuantityRemaining is decremented as this
/// lot is consumed by ProductionBatches (traceability rule: "supply/raw stock traces to
/// purchase lots"). RawMaterial.stock is always the sum of QuantityRemaining across lots —
/// never a separately editable number.
/// </summary>
public class PurchaseLotItem : TenantAwareEntity
{
    public Guid PurchaseLotId { get; set; }
    public PurchaseLot PurchaseLot { get; set; } = null!;

    public Guid RawMaterialId { get; set; }
    public RawMaterial RawMaterial { get; set; } = null!;

    public decimal Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;

    public decimal LineAmount { get; set; }

    /// <summary>LineAmount / Quantity, before tax/delivery are prorated in.</summary>
    public decimal BaseUnitCost { get; set; }

    /// <summary>This line's share of the PurchaseLot's TaxAmount, prorated by LineAmount.</summary>
    public decimal AllocatedTax { get; set; }

    /// <summary>This line's share of the PurchaseLot's DeliveryCharge, prorated by LineAmount.</summary>
    public decimal AllocatedDelivery { get; set; }

    /// <summary>(LineAmount + AllocatedTax + AllocatedDelivery) / Quantity — the true landed
    /// cost per unit. This is what flows into Recipe costing (Key Business Rule: "landed cost
    /// flows to recipes"). Full proration engine lands Day 2; Day 1 stores the field and may
    /// leave it equal to BaseUnitCost until then.</summary>
    public decimal LandedUnitCost { get; set; }

    /// <summary>Remaining unconsumed quantity from this lot. Decremented by ProductionConsumption
    /// ledger movements. Starts equal to Quantity.</summary>
    public decimal QuantityRemaining { get; set; }

    public DateTime? ExpiryDate { get; set; }
}
