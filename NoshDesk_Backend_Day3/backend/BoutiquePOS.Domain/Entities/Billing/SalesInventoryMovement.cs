using BoutiquePOS.Domain.Common;

namespace BoutiquePOS.Domain.Entities.Billing;

/// <summary>
/// Links a SaleItem to the exact InventoryLedger row it caused. Exists purely
/// for traceability ("which sale caused this stock deduction?") — the actual
/// stock deduction and ledger writing reuses Phase 2's InventoryStock and
/// InventoryLedger entities unchanged, via a new MovementType.Sale value.
/// </summary>
public class SalesInventoryMovement : TenantAwareEntity
{
    public Guid SaleId { get; set; }
    public Guid SaleItemId { get; set; }
    public Guid ProductVariantId { get; set; }
    public int QuantityDeducted { get; set; }
    public Guid InventoryLedgerId { get; set; }
}
