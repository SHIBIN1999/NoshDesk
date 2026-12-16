using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BoutiquePOS.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class NoshDeskMvpSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PinHash",
                table: "Users",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PrimaryTerminalId",
                table: "Users",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Currency",
                table: "Tenants",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LogoUrl",
                table: "Tenants",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReceiptFooterText",
                table: "Tenants",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CreditDays",
                table: "sales",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DeliveryCharge",
                table: "sales",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "DueDate",
                table: "sales",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ExtraCharge",
                table: "sales",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "SaleMode",
                table: "sales",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "SellerUserId",
                table: "sales",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "sales",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "TerminalId",
                table: "sales",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "CostSnapshot",
                table: "sale_items",
                type: "numeric(18,4)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsGift",
                table: "sale_items",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSample",
                table: "sale_items",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "ProductionBatchId",
                table: "sale_items",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DefaultShelfLifeDays",
                table: "Products",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "HasExpiry",
                table: "Products",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "Products",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "LowStockThreshold",
                table: "Products",
                type: "numeric(18,3)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ManualCost",
                table: "Products",
                type: "numeric(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "NetWeight",
                table: "Products",
                type: "numeric(18,3)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProductType",
                table: "Products",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "SellingPrice",
                table: "Products",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "SellingUnit",
                table: "Products",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<Guid>(
                name: "ProductVariantId",
                table: "inventory_ledger",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddColumn<Guid>(
                name: "BatchId",
                table: "inventory_ledger",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ProductId",
                table: "inventory_ledger",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PurchaseLotId",
                table: "inventory_ledger",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RawMaterialId",
                table: "inventory_ledger",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReferenceType",
                table: "inventory_ledger",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TerminalId",
                table: "inventory_ledger",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "credit_receivables",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SaleId = table.Column<Guid>(type: "uuid", nullable: false),
                    CustomerId = table.Column<Guid>(type: "uuid", nullable: true),
                    OriginalAmount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    CollectedAmount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    Balance = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    DueDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    WrittenOffAmount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    WriteOffReason = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_credit_receivables", x => x.Id);
                    table.ForeignKey(
                        name: "FK_credit_receivables_customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_credit_receivables_sales_SaleId",
                        column: x => x.SaleId,
                        principalTable: "sales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "purchase_lots",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SupplierId = table.Column<Guid>(type: "uuid", nullable: false),
                    PurchaseDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    InvoiceNumber = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    TaxAmount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    DeliveryCharge = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    PaidBy = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    TotalAmount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_purchase_lots", x => x.Id);
                    table.ForeignKey(
                        name: "FK_purchase_lots_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Suppliers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "raw_materials",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Category = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Unit = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ReorderLevel = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_raw_materials", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "recipes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    IsActiveVersion = table.Column<bool>(type: "boolean", nullable: false),
                    StandardYield = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    PackagingCost = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    LabourHours = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    LabourRate = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    ElectricityHours = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    ElectricityRate = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    OverheadPercent = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    SalesExpensePercent = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    MarketingExpensePercent = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    MakingProcess = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    Notes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    CalculatedBatchCost = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    CalculatedUnitCost = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    GrossMarginPercent = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_recipes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_recipes_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "terminals",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Location = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    PartnerName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    EventStartDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    EventEndDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_terminals", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "purchase_lot_items",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PurchaseLotId = table.Column<Guid>(type: "uuid", nullable: false),
                    RawMaterialId = table.Column<Guid>(type: "uuid", nullable: false),
                    Quantity = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    Unit = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    LineAmount = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    BaseUnitCost = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    AllocatedTax = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    AllocatedDelivery = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    LandedUnitCost = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    QuantityRemaining = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    ExpiryDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_purchase_lot_items", x => x.Id);
                    table.ForeignKey(
                        name: "FK_purchase_lot_items_purchase_lots_PurchaseLotId",
                        column: x => x.PurchaseLotId,
                        principalTable: "purchase_lots",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_purchase_lot_items_raw_materials_RawMaterialId",
                        column: x => x.RawMaterialId,
                        principalTable: "raw_materials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "production_batches",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                    BatchCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    RecipeId = table.Column<Guid>(type: "uuid", nullable: true),
                    ActualYield = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    ManufactureDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ExpiryDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UnitCostSnapshot = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    TotalBatchCost = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    ProducedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    Notes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    QuantityAvailable = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_production_batches", x => x.Id);
                    table.ForeignKey(
                        name: "FK_production_batches_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_production_batches_recipes_RecipeId",
                        column: x => x.RecipeId,
                        principalTable: "recipes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "recipe_items",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RecipeId = table.Column<Guid>(type: "uuid", nullable: false),
                    RawMaterialId = table.Column<Guid>(type: "uuid", nullable: false),
                    QuantityRequired = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    Unit = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_recipe_items", x => x.Id);
                    table.ForeignKey(
                        name: "FK_recipe_items_raw_materials_RawMaterialId",
                        column: x => x.RawMaterialId,
                        principalTable: "raw_materials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_recipe_items_recipes_RecipeId",
                        column: x => x.RecipeId,
                        principalTable: "recipes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "expenses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TerminalId = table.Column<Guid>(type: "uuid", nullable: true),
                    Scope = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Category = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    ExpenseDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    PaidBy = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    Notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    Classification = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CreatedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_expenses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_expenses_terminals_TerminalId",
                        column: x => x.TerminalId,
                        principalTable: "terminals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "terminal_sessions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TerminalId = table.Column<Guid>(type: "uuid", nullable: false),
                    BusinessDate = table.Column<DateOnly>(type: "date", nullable: false),
                    OpenedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    OpeningFloat = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    OpenedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ClosedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CashIn = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    CashOut = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    Withdrawals = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    ExpectedCash = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    CountedCash = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    Difference = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    ClosingNote = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_terminal_sessions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_terminal_sessions_terminals_TerminalId",
                        column: x => x.TerminalId,
                        principalTable: "terminals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "stock_allocations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TerminalId = table.Column<Guid>(type: "uuid", nullable: false),
                    AllocatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    AllocatedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    ProductionBatchId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_stock_allocations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_stock_allocations_production_batches_ProductionBatchId",
                        column: x => x.ProductionBatchId,
                        principalTable: "production_batches",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_stock_allocations_terminals_TerminalId",
                        column: x => x.TerminalId,
                        principalTable: "terminals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "stock_allocation_lines",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    StockAllocationId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProductionBatchId = table.Column<Guid>(type: "uuid", nullable: false),
                    QuantityAllocated = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    QuantitySold = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    QuantityReturned = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    QuantityWasted = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    QuantityAtTerminal = table.Column<decimal>(type: "numeric(18,4)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_stock_allocation_lines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_stock_allocation_lines_production_batches_ProductionBatchId",
                        column: x => x.ProductionBatchId,
                        principalTable: "production_batches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_stock_allocation_lines_stock_allocations_StockAllocationId",
                        column: x => x.StockAllocationId,
                        principalTable: "stock_allocations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Users_PrimaryTerminalId",
                table: "Users",
                column: "PrimaryTerminalId");

            migrationBuilder.CreateIndex(
                name: "IX_sales_TenantId_TerminalId",
                table: "sales",
                columns: new[] { "TenantId", "TerminalId" });

            migrationBuilder.CreateIndex(
                name: "IX_sales_TerminalId",
                table: "sales",
                column: "TerminalId");

            migrationBuilder.CreateIndex(
                name: "IX_inventory_ledger_ProductId",
                table: "inventory_ledger",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_inventory_ledger_RawMaterialId",
                table: "inventory_ledger",
                column: "RawMaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_inventory_ledger_TenantId_ProductId",
                table: "inventory_ledger",
                columns: new[] { "TenantId", "ProductId" });

            migrationBuilder.CreateIndex(
                name: "IX_inventory_ledger_TenantId_RawMaterialId",
                table: "inventory_ledger",
                columns: new[] { "TenantId", "RawMaterialId" });

            migrationBuilder.CreateIndex(
                name: "IX_inventory_ledger_TenantId_TerminalId",
                table: "inventory_ledger",
                columns: new[] { "TenantId", "TerminalId" });

            migrationBuilder.CreateIndex(
                name: "IX_inventory_ledger_TerminalId",
                table: "inventory_ledger",
                column: "TerminalId");

            migrationBuilder.CreateIndex(
                name: "IX_credit_receivables_CustomerId",
                table: "credit_receivables",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_credit_receivables_SaleId",
                table: "credit_receivables",
                column: "SaleId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_credit_receivables_TenantId_Status",
                table: "credit_receivables",
                columns: new[] { "TenantId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_expenses_TenantId_ExpenseDate",
                table: "expenses",
                columns: new[] { "TenantId", "ExpenseDate" });

            migrationBuilder.CreateIndex(
                name: "IX_expenses_TerminalId",
                table: "expenses",
                column: "TerminalId");

            migrationBuilder.CreateIndex(
                name: "IX_production_batches_ProductId",
                table: "production_batches",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_production_batches_RecipeId",
                table: "production_batches",
                column: "RecipeId");

            migrationBuilder.CreateIndex(
                name: "IX_production_batches_TenantId_BatchCode",
                table: "production_batches",
                columns: new[] { "TenantId", "BatchCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_production_batches_TenantId_ExpiryDate",
                table: "production_batches",
                columns: new[] { "TenantId", "ExpiryDate" });

            migrationBuilder.CreateIndex(
                name: "IX_production_batches_TenantId_ProductId",
                table: "production_batches",
                columns: new[] { "TenantId", "ProductId" });

            migrationBuilder.CreateIndex(
                name: "IX_purchase_lot_items_PurchaseLotId",
                table: "purchase_lot_items",
                column: "PurchaseLotId");

            migrationBuilder.CreateIndex(
                name: "IX_purchase_lot_items_RawMaterialId",
                table: "purchase_lot_items",
                column: "RawMaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_purchase_lot_items_TenantId_RawMaterialId",
                table: "purchase_lot_items",
                columns: new[] { "TenantId", "RawMaterialId" });

            migrationBuilder.CreateIndex(
                name: "IX_purchase_lots_SupplierId",
                table: "purchase_lots",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_purchase_lots_TenantId_PurchaseDate",
                table: "purchase_lots",
                columns: new[] { "TenantId", "PurchaseDate" });

            migrationBuilder.CreateIndex(
                name: "IX_raw_materials_TenantId_Name",
                table: "raw_materials",
                columns: new[] { "TenantId", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_recipe_items_RawMaterialId",
                table: "recipe_items",
                column: "RawMaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_recipe_items_RecipeId",
                table: "recipe_items",
                column: "RecipeId");

            migrationBuilder.CreateIndex(
                name: "IX_recipe_items_TenantId_RecipeId",
                table: "recipe_items",
                columns: new[] { "TenantId", "RecipeId" });

            migrationBuilder.CreateIndex(
                name: "IX_recipes_ProductId",
                table: "recipes",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_recipes_TenantId_ProductId_IsActiveVersion",
                table: "recipes",
                columns: new[] { "TenantId", "ProductId", "IsActiveVersion" });

            migrationBuilder.CreateIndex(
                name: "IX_stock_allocation_lines_ProductionBatchId",
                table: "stock_allocation_lines",
                column: "ProductionBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_stock_allocation_lines_StockAllocationId",
                table: "stock_allocation_lines",
                column: "StockAllocationId");

            migrationBuilder.CreateIndex(
                name: "IX_stock_allocation_lines_TenantId_ProductionBatchId",
                table: "stock_allocation_lines",
                columns: new[] { "TenantId", "ProductionBatchId" });

            migrationBuilder.CreateIndex(
                name: "IX_stock_allocations_ProductionBatchId",
                table: "stock_allocations",
                column: "ProductionBatchId");

            migrationBuilder.CreateIndex(
                name: "IX_stock_allocations_TenantId_TerminalId",
                table: "stock_allocations",
                columns: new[] { "TenantId", "TerminalId" });

            migrationBuilder.CreateIndex(
                name: "IX_stock_allocations_TerminalId",
                table: "stock_allocations",
                column: "TerminalId");

            migrationBuilder.CreateIndex(
                name: "IX_terminal_sessions_TenantId_TerminalId_BusinessDate",
                table: "terminal_sessions",
                columns: new[] { "TenantId", "TerminalId", "BusinessDate" });

            migrationBuilder.CreateIndex(
                name: "IX_terminal_sessions_TerminalId",
                table: "terminal_sessions",
                column: "TerminalId");

            migrationBuilder.CreateIndex(
                name: "IX_terminals_TenantId_Name",
                table: "terminals",
                columns: new[] { "TenantId", "Name" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_inventory_ledger_Products_ProductId",
                table: "inventory_ledger",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_inventory_ledger_raw_materials_RawMaterialId",
                table: "inventory_ledger",
                column: "RawMaterialId",
                principalTable: "raw_materials",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_inventory_ledger_terminals_TerminalId",
                table: "inventory_ledger",
                column: "TerminalId",
                principalTable: "terminals",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_sales_terminals_TerminalId",
                table: "sales",
                column: "TerminalId",
                principalTable: "terminals",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_terminals_PrimaryTerminalId",
                table: "Users",
                column: "PrimaryTerminalId",
                principalTable: "terminals",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_inventory_ledger_Products_ProductId",
                table: "inventory_ledger");

            migrationBuilder.DropForeignKey(
                name: "FK_inventory_ledger_raw_materials_RawMaterialId",
                table: "inventory_ledger");

            migrationBuilder.DropForeignKey(
                name: "FK_inventory_ledger_terminals_TerminalId",
                table: "inventory_ledger");

            migrationBuilder.DropForeignKey(
                name: "FK_sales_terminals_TerminalId",
                table: "sales");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_terminals_PrimaryTerminalId",
                table: "Users");

            migrationBuilder.DropTable(
                name: "credit_receivables");

            migrationBuilder.DropTable(
                name: "expenses");

            migrationBuilder.DropTable(
                name: "purchase_lot_items");

            migrationBuilder.DropTable(
                name: "recipe_items");

            migrationBuilder.DropTable(
                name: "stock_allocation_lines");

            migrationBuilder.DropTable(
                name: "terminal_sessions");

            migrationBuilder.DropTable(
                name: "purchase_lots");

            migrationBuilder.DropTable(
                name: "raw_materials");

            migrationBuilder.DropTable(
                name: "stock_allocations");

            migrationBuilder.DropTable(
                name: "production_batches");

            migrationBuilder.DropTable(
                name: "terminals");

            migrationBuilder.DropTable(
                name: "recipes");

            migrationBuilder.DropIndex(
                name: "IX_Users_PrimaryTerminalId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_sales_TenantId_TerminalId",
                table: "sales");

            migrationBuilder.DropIndex(
                name: "IX_sales_TerminalId",
                table: "sales");

            migrationBuilder.DropIndex(
                name: "IX_inventory_ledger_ProductId",
                table: "inventory_ledger");

            migrationBuilder.DropIndex(
                name: "IX_inventory_ledger_RawMaterialId",
                table: "inventory_ledger");

            migrationBuilder.DropIndex(
                name: "IX_inventory_ledger_TenantId_ProductId",
                table: "inventory_ledger");

            migrationBuilder.DropIndex(
                name: "IX_inventory_ledger_TenantId_RawMaterialId",
                table: "inventory_ledger");

            migrationBuilder.DropIndex(
                name: "IX_inventory_ledger_TenantId_TerminalId",
                table: "inventory_ledger");

            migrationBuilder.DropIndex(
                name: "IX_inventory_ledger_TerminalId",
                table: "inventory_ledger");

            migrationBuilder.DropColumn(
                name: "PinHash",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "PrimaryTerminalId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Currency",
                table: "Tenants");

            migrationBuilder.DropColumn(
                name: "LogoUrl",
                table: "Tenants");

            migrationBuilder.DropColumn(
                name: "ReceiptFooterText",
                table: "Tenants");

            migrationBuilder.DropColumn(
                name: "CreditDays",
                table: "sales");

            migrationBuilder.DropColumn(
                name: "DeliveryCharge",
                table: "sales");

            migrationBuilder.DropColumn(
                name: "DueDate",
                table: "sales");

            migrationBuilder.DropColumn(
                name: "ExtraCharge",
                table: "sales");

            migrationBuilder.DropColumn(
                name: "SaleMode",
                table: "sales");

            migrationBuilder.DropColumn(
                name: "SellerUserId",
                table: "sales");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "sales");

            migrationBuilder.DropColumn(
                name: "TerminalId",
                table: "sales");

            migrationBuilder.DropColumn(
                name: "CostSnapshot",
                table: "sale_items");

            migrationBuilder.DropColumn(
                name: "IsGift",
                table: "sale_items");

            migrationBuilder.DropColumn(
                name: "IsSample",
                table: "sale_items");

            migrationBuilder.DropColumn(
                name: "ProductionBatchId",
                table: "sale_items");

            migrationBuilder.DropColumn(
                name: "DefaultShelfLifeDays",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "HasExpiry",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "LowStockThreshold",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "ManualCost",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "NetWeight",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "ProductType",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "SellingPrice",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "SellingUnit",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "BatchId",
                table: "inventory_ledger");

            migrationBuilder.DropColumn(
                name: "ProductId",
                table: "inventory_ledger");

            migrationBuilder.DropColumn(
                name: "PurchaseLotId",
                table: "inventory_ledger");

            migrationBuilder.DropColumn(
                name: "RawMaterialId",
                table: "inventory_ledger");

            migrationBuilder.DropColumn(
                name: "ReferenceType",
                table: "inventory_ledger");

            migrationBuilder.DropColumn(
                name: "TerminalId",
                table: "inventory_ledger");

            migrationBuilder.AlterColumn<Guid>(
                name: "ProductVariantId",
                table: "inventory_ledger",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);
        }
    }
}
