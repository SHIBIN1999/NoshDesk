using BoutiquePOS.Domain.Entities;
using BoutiquePOS.Domain.Entities.Catalog;
using BoutiquePOS.Domain.Entities.Inventory;
using BoutiquePOS.Domain.Interfaces;
using BoutiquePOS.Infrastructure.Persistence.Configurations.Inventory;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using BoutiquePOS.Domain.Entities.Audit;
using BoutiquePOS.Domain.Entities.Printing;
using BoutiquePOS.Domain.Entities.Tax;
namespace BoutiquePOS.Infrastructure.Persistence;
// At the top of BoutiqueDbContext.cs — add this using:
using BoutiquePOS.Infrastructure.Persistence.Configurations.Supplier;
using BoutiquePOS.Domain.Entities.Purchasing;
using BoutiquePOS.Infrastructure.Persistence.Configurations.Purchasing;
// Phase 10 — Commerce Integrations
using BoutiquePOS.Domain.Entities.Integrations;
using BoutiquePOS.Infrastructure.Persistence.Configurations.Integrations;

// ── NoshDesk Day 1 — Conversion Foundation ─────────────────────────────────
using BoutiquePOS.Domain.Entities.Production;
using BoutiquePOS.Domain.Entities.Terminals;
using BoutiquePOS.Domain.Entities.Finance;
using BoutiquePOS.Infrastructure.Persistence.Configurations.Production;
using BoutiquePOS.Infrastructure.Persistence.Configurations.Terminals;
using BoutiquePOS.Infrastructure.Persistence.Configurations.Finance;

public class BoutiqueDbContext : DbContext, IAppDbContext
{
    public BoutiqueDbContext(DbContextOptions<BoutiqueDbContext> options) : base(options) { }

    // ── Phase 0 — Foundation ──────────────────────────────────────────────
    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<User> Users => Set<User>();

    // ── Phase 1 — Product Master ──────────────────────────────────────────
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductVariant> ProductVariants => Set<ProductVariant>();

    // ── Phase 2 — Inventory Management ───────────────────────────────────
    public DbSet<InventoryStock> InventoryStocks => Set<InventoryStock>();
    public DbSet<StockEntry> StockEntries => Set<StockEntry>();
    public DbSet<StockAdjustment> StockAdjustments => Set<StockAdjustment>();
    public DbSet<InventoryLedger> InventoryLedger => Set<InventoryLedger>();
    public DbSet<LowStockConfiguration> LowStockConfigurations => Set<LowStockConfiguration>();
    // ── Phase 3 — Billing ───────────────────────────────────────────────
    public DbSet<BoutiquePOS.Domain.Entities.Billing.InvoiceSequence> InvoiceSequences => Set<BoutiquePOS.Domain.Entities.Billing.InvoiceSequence>();
    public DbSet<BoutiquePOS.Domain.Entities.Billing.Sale> Sales => Set<BoutiquePOS.Domain.Entities.Billing.Sale>();
    public DbSet<BoutiquePOS.Domain.Entities.Billing.SaleItem> SaleItems => Set<BoutiquePOS.Domain.Entities.Billing.SaleItem>();
    public DbSet<BoutiquePOS.Domain.Entities.Billing.Payment> Payments => Set<BoutiquePOS.Domain.Entities.Billing.Payment>();
    public DbSet<BoutiquePOS.Domain.Entities.Billing.PaymentSplit> PaymentSplits => Set<BoutiquePOS.Domain.Entities.Billing.PaymentSplit>();
    public DbSet<BoutiquePOS.Domain.Entities.Billing.Invoice> Invoices => Set<BoutiquePOS.Domain.Entities.Billing.Invoice>();
    public DbSet<BoutiquePOS.Domain.Entities.Billing.SalesInventoryMovement> SalesInventoryMovements => Set<BoutiquePOS.Domain.Entities.Billing.SalesInventoryMovement>();

    // Phase 4 — Customer Management
    public DbSet<BoutiquePOS.Domain.Entities.Customer.Customer> Customers
    => Set<BoutiquePOS.Domain.Entities.Customer.Customer>();

    // ── Phase 5 — Returns ─────────────────────────────────────────────────
    public DbSet<BoutiquePOS.Domain.Entities.Returns.SaleReturn> SaleReturns => Set<BoutiquePOS.Domain.Entities.Returns.SaleReturn>();
    public DbSet<BoutiquePOS.Domain.Entities.Returns.SaleReturnItem> SaleReturnItems => Set<BoutiquePOS.Domain.Entities.Returns.SaleReturnItem>();
    public DbSet<BoutiquePOS.Domain.Entities.Returns.ExchangeTransaction> ExchangeTransactions => Set<BoutiquePOS.Domain.Entities.Returns.ExchangeTransaction>();
    public DbSet<BoutiquePOS.Domain.Entities.Returns.RefundTransaction> RefundTransactions => Set<BoutiquePOS.Domain.Entities.Returns.RefundTransaction>();
    public DbSet<BoutiquePOS.Domain.Entities.Returns.ReturnLedger> ReturnLedger => Set<BoutiquePOS.Domain.Entities.Returns.ReturnLedger>();

    // Phase 7 — GST, Printing, Audit
    public DbSet<GstConfiguration> GstConfigurations => Set<GstConfiguration>();
    public DbSet<HsnCode> HsnCodes => Set<HsnCode>();
    public DbSet<ProductTaxMapping> ProductTaxMappings => Set<ProductTaxMapping>();
    public DbSet<InvoicePrintLog> InvoicePrintLogs => Set<InvoicePrintLog>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    // Inside the class — with the other DbSet properties:
    public DbSet<BoutiquePOS.Domain.Entities.Supplier.Supplier> Suppliers => Set<BoutiquePOS.Domain.Entities.Supplier.Supplier>();
    public DbSet<BoutiquePOS.Domain.Entities.Supplier.SupplierContact> SupplierContacts => Set<BoutiquePOS.Domain.Entities.Supplier.SupplierContact>();


    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
    public DbSet<PurchaseOrderLineItem> PurchaseOrderLineItems => Set<PurchaseOrderLineItem>();
    public DbSet<GoodsReceipt> GoodsReceipts => Set<GoodsReceipt>();
    public DbSet<GoodsReceiptLineItem> GoodsReceiptLineItems => Set<GoodsReceiptLineItem>();

    // ── Phase 10 — Commerce Integrations ─────────────────────────────────
    public DbSet<IntegrationProvider> IntegrationProviders => Set<IntegrationProvider>();
    public DbSet<IntegrationCredential> IntegrationCredentials => Set<IntegrationCredential>();
    public DbSet<IntegrationMapping> IntegrationMappings => Set<IntegrationMapping>();
    public DbSet<ExternalProductMapping> ExternalProductMappings => Set<ExternalProductMapping>();
    public DbSet<ExternalOrder> ExternalOrders => Set<ExternalOrder>();
    public DbSet<ExternalOrderItem> ExternalOrderItems => Set<ExternalOrderItem>();
    public DbSet<IntegrationSyncLog> IntegrationSyncLogs => Set<IntegrationSyncLog>();
    public DbSet<IntegrationErrorLog> IntegrationErrorLogs => Set<IntegrationErrorLog>();
    public DbSet<NotificationQueue> NotificationQueue => Set<NotificationQueue>();

    // ── NoshDesk Day 1 — Conversion Foundation ─────────────────────────────
    public DbSet<RawMaterial> RawMaterials => Set<RawMaterial>();
    public DbSet<Recipe> Recipes => Set<Recipe>();
    public DbSet<RecipeItem> RecipeItems => Set<RecipeItem>();
    public DbSet<PurchaseLot> PurchaseLots => Set<PurchaseLot>();
    public DbSet<PurchaseLotItem> PurchaseLotItems => Set<PurchaseLotItem>();
    public DbSet<ProductionBatch> ProductionBatches => Set<ProductionBatch>();
    public DbSet<StockAllocation> StockAllocations => Set<StockAllocation>();
    public DbSet<StockAllocationLine> StockAllocationLines => Set<StockAllocationLine>();
    public DbSet<Terminal> Terminals => Set<Terminal>();
    public DbSet<TerminalSession> TerminalSessions => Set<TerminalSession>();
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<CreditReceivable> CreditReceivables => Set<CreditReceivable>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ── Phase 0: Tenant ───────────────────────────────────────────────
        modelBuilder.Entity<Tenant>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Slug).IsRequired().HasMaxLength(100);
            entity.HasIndex(e => e.Slug).IsUnique();
        });

        // ── Phase 0: User ─────────────────────────────────────────────────
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.Property(e => e.FullName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Role).HasMaxLength(50);
            entity.HasIndex(e => new { e.TenantId, e.Email }).IsUnique();
        });

        // ── Phase 1: Category ─────────────────────────────────────────────
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.HasIndex(e => new { e.TenantId, e.Name }).IsUnique();
        });

        // ── Phase 1: Brand ────────────────────────────────────────────────
        modelBuilder.Entity<Brand>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.HasIndex(e => new { e.TenantId, e.Name }).IsUnique();
        });

        // ── Phase 1: Product ──────────────────────────────────────────────
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(300);
            entity.Property(e => e.ProductCode).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.GstRate).HasColumnType("numeric(5,2)");
            entity.HasIndex(e => new { e.TenantId, e.ProductCode }).IsUnique();
            entity.HasOne(e => e.Category)
                  .WithMany()
                  .HasForeignKey(e => e.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Brand)
                  .WithMany()
                  .HasForeignKey(e => e.BrandId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ── Phase 1: ProductVariant ───────────────────────────────────────
        modelBuilder.Entity<ProductVariant>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Sku).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Size).HasMaxLength(50);
            entity.Property(e => e.Color).HasMaxLength(50);
            entity.Property(e => e.CostPrice).HasColumnType("numeric(18,2)");
            entity.Property(e => e.SellingPrice).HasColumnType("numeric(18,2)");
            entity.HasIndex(e => new { e.TenantId, e.Sku }).IsUnique();
            entity.HasOne(e => e.Product)
                  .WithMany(p => p.Variants)
                  .HasForeignKey(e => e.ProductId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // ── Phase 2: Inventory ────────────────────────────────────────────
        modelBuilder.ApplyConfiguration(new InventoryStockConfiguration());
        modelBuilder.ApplyConfiguration(new StockEntryConfiguration());
        modelBuilder.ApplyConfiguration(new StockAdjustmentConfiguration());
        modelBuilder.ApplyConfiguration(new InventoryLedgerConfiguration());
        modelBuilder.ApplyConfiguration(new LowStockConfigurationConfiguration());
        // ── Phase 3: Billing ──────────────────────────────────────────────
        modelBuilder.ApplyConfiguration(new BoutiquePOS.Infrastructure.Persistence.Configurations.Billing.InvoiceSequenceConfiguration());
        modelBuilder.ApplyConfiguration(new BoutiquePOS.Infrastructure.Persistence.Configurations.Billing.SaleConfiguration());
        modelBuilder.ApplyConfiguration(new BoutiquePOS.Infrastructure.Persistence.Configurations.Billing.SaleItemConfiguration());
        modelBuilder.ApplyConfiguration(new BoutiquePOS.Infrastructure.Persistence.Configurations.Billing.PaymentConfiguration());
        modelBuilder.ApplyConfiguration(new BoutiquePOS.Infrastructure.Persistence.Configurations.Billing.PaymentSplitConfiguration());
        modelBuilder.ApplyConfiguration(new BoutiquePOS.Infrastructure.Persistence.Configurations.Billing.InvoiceConfiguration());
        modelBuilder.ApplyConfiguration(new BoutiquePOS.Infrastructure.Persistence.Configurations.Billing.SalesInventoryMovementConfiguration());

        // ── Phase 4: Customer Management ─────────────────────────────────────
        modelBuilder.ApplyConfiguration(new BoutiquePOS.Infrastructure.Persistence.Configurations.Customer.CustomerConfiguration());

        // ── Phase 5: Returns ──────────────────────────────────────────────
        modelBuilder.ApplyConfiguration(new BoutiquePOS.Infrastructure.Persistence.Configurations.Returns.SaleReturnConfiguration());
        modelBuilder.ApplyConfiguration(new BoutiquePOS.Infrastructure.Persistence.Configurations.Returns.SaleReturnItemConfiguration());
        modelBuilder.ApplyConfiguration(new BoutiquePOS.Infrastructure.Persistence.Configurations.Returns.ExchangeTransactionConfiguration());
        modelBuilder.ApplyConfiguration(new BoutiquePOS.Infrastructure.Persistence.Configurations.Returns.RefundTransactionConfiguration());
        modelBuilder.ApplyConfiguration(new BoutiquePOS.Infrastructure.Persistence.Configurations.Returns.ReturnLedgerConfiguration());

        // Inside OnModelCreating — with the other ApplyConfiguration calls:
        modelBuilder.ApplyConfiguration(new SupplierConfiguration());
        modelBuilder.ApplyConfiguration(new SupplierContactConfiguration());


        // ── Phase 9: Purchase Orders ────────────────────────────────────────
        modelBuilder.ApplyConfiguration(new PurchaseOrderConfiguration());
        modelBuilder.ApplyConfiguration(new PurchaseOrderLineItemConfiguration());
        modelBuilder.ApplyConfiguration(new GoodsReceiptConfiguration());
        modelBuilder.ApplyConfiguration(new GoodsReceiptLineItemConfiguration());

        // ── Phase 10: Commerce Integrations ──────────────────────────────
        modelBuilder.ApplyConfiguration(new IntegrationProviderConfiguration());
        modelBuilder.ApplyConfiguration(new IntegrationCredentialConfiguration());
        modelBuilder.ApplyConfiguration(new IntegrationMappingConfiguration());
        modelBuilder.ApplyConfiguration(new ExternalProductMappingConfiguration());
        modelBuilder.ApplyConfiguration(new ExternalOrderConfiguration());
        modelBuilder.ApplyConfiguration(new ExternalOrderItemConfiguration());
        modelBuilder.ApplyConfiguration(new IntegrationSyncLogConfiguration());
        modelBuilder.ApplyConfiguration(new IntegrationErrorLogConfiguration());
        modelBuilder.ApplyConfiguration(new NotificationQueueConfiguration());

        // ── NoshDesk Day 1: Catalogue & Food Production Entities ───────────
        modelBuilder.Entity<Product>(entity =>
        {
            entity.Property(e => e.SellingPrice).HasColumnType("numeric(18,2)");
            entity.Property(e => e.ManualCost).HasColumnType("numeric(18,2)");
            entity.Property(e => e.NetWeight).HasColumnType("numeric(18,3)");
            entity.Property(e => e.LowStockThreshold).HasColumnType("numeric(18,3)");
            entity.Property(e => e.ProductType).HasConversion<string>().HasMaxLength(30);
            entity.Property(e => e.SellingUnit).HasConversion<string>().HasMaxLength(20);
        });

        modelBuilder.ApplyConfiguration(new RawMaterialConfiguration());
        modelBuilder.ApplyConfiguration(new RecipeConfiguration());
        modelBuilder.ApplyConfiguration(new RecipeItemConfiguration());
        modelBuilder.ApplyConfiguration(new PurchaseLotConfiguration());
        modelBuilder.ApplyConfiguration(new PurchaseLotItemConfiguration());
        modelBuilder.ApplyConfiguration(new ProductionBatchConfiguration());
        modelBuilder.ApplyConfiguration(new StockAllocationConfiguration());
        modelBuilder.ApplyConfiguration(new StockAllocationLineConfiguration());
        modelBuilder.ApplyConfiguration(new TerminalConfiguration());
        modelBuilder.ApplyConfiguration(new TerminalSessionConfiguration());
        modelBuilder.ApplyConfiguration(new ExpenseConfiguration());
        modelBuilder.ApplyConfiguration(new CreditReceivableConfiguration());

        // Tenant — NoshDesk Day 1 additions
        modelBuilder.Entity<Tenant>(entity =>
        {
            entity.Property(e => e.Currency).IsRequired().HasMaxLength(10);
            entity.Property(e => e.LogoUrl).HasMaxLength(500);
            entity.Property(e => e.ReceiptFooterText).HasMaxLength(1000);
        });

        // User — NoshDesk Day 1 additions
        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(e => e.PinHash).HasMaxLength(300);
            entity.HasOne(e => e.PrimaryTerminal)
                  .WithMany()
                  .HasForeignKey(e => e.PrimaryTerminalId)
                  .IsRequired(false)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        // ── NoshDesk Day 2 fix ──────────────────────────────────────────────
        // Npgsql refuses to write a DateTime with Kind=Unspecified into a
        // "timestamp with time zone" column — it requires Kind=Utc explicitly. Every
        // DateTime that originates from DateTime.UtcNow inside a handler is already fine,
        // but any DateTime that comes straight from a user request (Purchase Date,
        // Manufacture Date, Waste Date, Terminal event dates, ...) arrives with
        // Kind=Unspecified after JSON deserialization and would throw
        // "Cannot write DateTime with Kind=Unspecified..." at save time.
        //
        // Rather than fix this one handler/property at a time (easy to miss one — this is
        // exactly the bug a manual test run surfaced), every DateTime and DateTime? property
        // on every entity is given a value converter here that stamps Kind=Utc on write.
        // This does not change what instant in time is stored — Postgres "timestamp with
        // time zone" always stores UTC on disk regardless of the .NET Kind tag; this only
        // satisfies Npgsql's requirement that the tag say so explicitly. Placed at the end of
        // OnModelCreating so it applies uniformly across every entity already configured
        // above, without needing to touch each one individually.
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties())
            {
                if (property.ClrType == typeof(DateTime))
                {
                    property.SetValueConverter(new ValueConverter<DateTime, DateTime>(
                        v => v.Kind == DateTimeKind.Utc ? v : DateTime.SpecifyKind(v, DateTimeKind.Utc),
                        v => DateTime.SpecifyKind(v, DateTimeKind.Utc)));
                }
                else if (property.ClrType == typeof(DateTime?))
                {
                    property.SetValueConverter(new ValueConverter<DateTime?, DateTime?>(
                        v => v.HasValue && v.Value.Kind != DateTimeKind.Utc ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v,
                        v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v));
                }
            }
        }
    }
}
