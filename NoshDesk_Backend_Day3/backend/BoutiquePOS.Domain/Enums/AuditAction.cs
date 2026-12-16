namespace BoutiquePOS.Domain.Enums;

public enum AuditAction
{
    // Phase 7 — GST & Tax
    GstConfigurationCreated = 1,
    GstConfigurationUpdated = 2,
    HsnCodeCreated          = 3,
    HsnCodeUpdated          = 4,
    ProductTaxMappingSet    = 5,

    // Phase 3 — Billing
    InvoiceGenerated        = 10,
    InvoicePrinted          = 11,
    InvoiceReprinted        = 12,

    // Phase 2 — Inventory
    StockEntryAdded         = 20,
    StockAdjusted           = 21,

    // Phase 5 — Returns
    SaleReturn              = 30,
    ExchangeProcessed       = 31,
    RefundRecorded          = 32,

    // Phase 0 — Auth
    UserLoggedIn            = 40,
    UserRegistered          = 41,

    // Phase 8 — Supplier Management
    SupplierCreated         = 50,
    SupplierUpdated         = 51,
    SupplierDeactivated     = 52,

    // Phase 9 — Purchase Orders
    PurchaseOrderCreated    = 60,
    PurchaseOrderUpdated    = 61,
    PurchaseOrderSubmitted  = 62,
    PurchaseOrderApproved   = 63,
    PurchaseOrderCancelled  = 64,
    PurchaseOrderClosed     = 65,
    GoodsReceiptPosted      = 66,
}
