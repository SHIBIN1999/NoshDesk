namespace BoutiquePOS.Domain.Enums;

public enum MovementType
{
    StockEntry,
    Adjustment,
    Sale,

    // Phase 5 — Returns
    SaleReturn,
    Exchange,

    // Phase 9 — Purchase Orders
    GoodsReceipt,

    // ── NoshDesk Day 1 — extended movement types for the food-production chain ──
    // (Purchase Raw Material -> Recipe -> Production Batch -> Central Stock -> Allocation)
    PurchaseReceipt,
    RawMaterialWaste,
    ProductionConsumption,
    ProductionOutput,
    AllocationOut,
    AllocationIn,
    ReturnToCentral,
    TerminalWaste,
    TransferOut,
    TransferIn
}
