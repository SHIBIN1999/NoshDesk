using BoutiquePOS.Domain.Entities;
using BoutiquePOS.Domain.Entities.Catalog;
using BoutiquePOS.Domain.Entities.Inventory;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using BoutiquePOS.Domain.Entities.Purchasing;
using BoutiquePOS.Domain.Entities.Integrations;
using BoutiquePOS.Domain.Entities.Production;
using BoutiquePOS.Domain.Entities.Terminals;
using BoutiquePOS.Domain.Entities.Finance;

namespace BoutiquePOS.Domain.Interfaces;

public interface IAppDbContext
{
    // NoshDesk Day 2 — exposes the underlying DatabaseFacade so handlers that must be
    // explicitly transactional (ProductionBatch_Create_Handler — "must be atomic" per
    // the Day 2 spec) can use Database.BeginTransactionAsync()/CommitAsync()/
    // RollbackAsync() instead of relying only on SaveChangesAsync's implicit
    // single-call transaction.
    DatabaseFacade Database { get; }

    // Phase 0 — Foundation
    DbSet<Tenant> Tenants { get; }
    DbSet<User> Users { get; }

    // Phase 1 — Product Master
    DbSet<Category> Categories { get; }
    DbSet<Brand> Brands { get; }
    DbSet<Product> Products { get; }
    DbSet<ProductVariant> ProductVariants { get; }

    // Phase 2 — Inventory Management
    DbSet<InventoryStock> InventoryStocks { get; }
    DbSet<StockEntry> StockEntries { get; }
    DbSet<StockAdjustment> StockAdjustments { get; }
    DbSet<InventoryLedger> InventoryLedger { get; }
    DbSet<LowStockConfiguration> LowStockConfigurations { get; }

    // Phase 3 — Billing
    DbSet<BoutiquePOS.Domain.Entities.Billing.InvoiceSequence> InvoiceSequences { get; }
    DbSet<BoutiquePOS.Domain.Entities.Billing.Sale> Sales { get; }
    DbSet<BoutiquePOS.Domain.Entities.Billing.SaleItem> SaleItems { get; }
    DbSet<BoutiquePOS.Domain.Entities.Billing.Payment> Payments { get; }
    DbSet<BoutiquePOS.Domain.Entities.Billing.PaymentSplit> PaymentSplits { get; }
    DbSet<BoutiquePOS.Domain.Entities.Billing.Invoice> Invoices { get; }
    DbSet<BoutiquePOS.Domain.Entities.Billing.SalesInventoryMovement> SalesInventoryMovements { get; }

    // Phase 4 — Customer Management
    DbSet<BoutiquePOS.Domain.Entities.Customer.Customer> Customers { get; }

    // Phase 5 — Returns
    DbSet<BoutiquePOS.Domain.Entities.Returns.SaleReturn> SaleReturns { get; }
    DbSet<BoutiquePOS.Domain.Entities.Returns.SaleReturnItem> SaleReturnItems { get; }
    DbSet<BoutiquePOS.Domain.Entities.Returns.ExchangeTransaction> ExchangeTransactions { get; }
    DbSet<BoutiquePOS.Domain.Entities.Returns.RefundTransaction> RefundTransactions { get; }
    DbSet<BoutiquePOS.Domain.Entities.Returns.ReturnLedger> ReturnLedger { get; }

    // Phase 7 — GST, Printing, Audit
    DbSet<BoutiquePOS.Domain.Entities.Tax.GstConfiguration>     GstConfigurations  { get; }
    DbSet<BoutiquePOS.Domain.Entities.Tax.HsnCode>              HsnCodes           { get; }
    DbSet<BoutiquePOS.Domain.Entities.Tax.ProductTaxMapping>    ProductTaxMappings { get; }
    DbSet<BoutiquePOS.Domain.Entities.Printing.InvoicePrintLog> InvoicePrintLogs   { get; }
    DbSet<BoutiquePOS.Domain.Entities.Audit.AuditLog>           AuditLogs          { get; }

    // Phase 8 — Supplier Management
    DbSet<BoutiquePOS.Domain.Entities.Supplier.Supplier>        Suppliers          { get; }
    DbSet<BoutiquePOS.Domain.Entities.Supplier.SupplierContact> SupplierContacts   { get; }

     // Phase 9 — Purchase Orders
    DbSet<PurchaseOrder> PurchaseOrders { get; }
    DbSet<PurchaseOrderLineItem> PurchaseOrderLineItems { get; }
    DbSet<GoodsReceipt> GoodsReceipts { get; }
    DbSet<GoodsReceiptLineItem> GoodsReceiptLineItems { get; }

    // Phase 10 — Commerce Integrations
    DbSet<IntegrationProvider>     IntegrationProviders     { get; }
    DbSet<IntegrationCredential>   IntegrationCredentials   { get; }
    DbSet<IntegrationMapping>      IntegrationMappings      { get; }
    DbSet<ExternalProductMapping>  ExternalProductMappings  { get; }
    DbSet<ExternalOrder>           ExternalOrders           { get; }
    DbSet<ExternalOrderItem>       ExternalOrderItems       { get; }
    DbSet<IntegrationSyncLog>      IntegrationSyncLogs      { get; }
    DbSet<IntegrationErrorLog>     IntegrationErrorLogs     { get; }
    DbSet<NotificationQueue>       NotificationQueue        { get; }

    // ── NoshDesk Day 1 — Conversion Foundation ─────────────────────────────
    DbSet<RawMaterial>         RawMaterials         { get; }
    DbSet<Recipe>              Recipes              { get; }
    DbSet<RecipeItem>          RecipeItems          { get; }
    DbSet<PurchaseLot>         PurchaseLots         { get; }
    DbSet<PurchaseLotItem>     PurchaseLotItems     { get; }
    DbSet<ProductionBatch>     ProductionBatches    { get; }
    DbSet<StockAllocation>     StockAllocations     { get; }
    DbSet<StockAllocationLine> StockAllocationLines { get; }
    DbSet<Terminal>            Terminals            { get; }
    DbSet<TerminalSession>     TerminalSessions     { get; }
    DbSet<Expense>             Expenses             { get; }
    DbSet<CreditReceivable>    CreditReceivables    { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
