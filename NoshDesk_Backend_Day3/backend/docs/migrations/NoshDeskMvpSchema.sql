-- ============================================================================
-- NoshDesk Day 1 — MVP Schema (hand-written DDL sketch, for review only)
-- See README.md in this folder — run `dotnet ef migrations add` for the real migration.
-- ============================================================================

-- ── Extend existing tables ──────────────────────────────────────────────────

ALTER TABLE "Tenants"
    ADD COLUMN "Currency" varchar(10) NOT NULL DEFAULT 'INR',
    ADD COLUMN "LogoUrl" varchar(500) NULL,
    ADD COLUMN "ReceiptFooterText" varchar(1000) NULL;

ALTER TABLE "Users"
    ADD COLUMN "PinHash" varchar(300) NULL,
    ADD COLUMN "PrimaryTerminalId" uuid NULL;
-- Role column already exists (stored per pre-existing EF convention); no rename needed —
-- enum member names changed in code (BoutiqueOwner->Owner, StoreManager->Manager,
-- Cashier->Salesperson, +Board) but the underlying storage mechanism is unchanged.
-- IMPORTANT: if Role is persisted as an int (EF default, no HasConversion<string>), the
-- ordinal values shifted because Board was inserted before Owner in the enum — a data
-- migration UPDATE statement remapping old ordinals to new ones is required for any
-- database with existing rows. See docs/KNOWN_GAPS_AND_CLARIFICATIONS.md.

ALTER TABLE "Products"
    ADD COLUMN "ProductType" varchar(30) NOT NULL DEFAULT 'Standard',
    ADD COLUMN "SellingUnit" varchar(20) NOT NULL DEFAULT 'Piece',
    ADD COLUMN "SellingPrice" numeric(18,2) NOT NULL DEFAULT 0,
    ADD COLUMN "ManualCost" numeric(18,2) NULL,
    ADD COLUMN "NetWeight" numeric(18,3) NULL,
    ADD COLUMN "LowStockThreshold" numeric(18,3) NOT NULL DEFAULT 0,
    ADD COLUMN "HasExpiry" boolean NOT NULL DEFAULT false,
    ADD COLUMN "DefaultShelfLifeDays" integer NULL,
    ADD COLUMN "ImageUrl" varchar(1000) NULL;

ALTER TABLE "inventory_ledger"
    ALTER COLUMN "ProductVariantId" DROP NOT NULL,
    ADD COLUMN "ProductId" uuid NULL,
    ADD COLUMN "RawMaterialId" uuid NULL,
    ADD COLUMN "ReferenceType" varchar(100) NULL,
    ADD COLUMN "BatchId" uuid NULL,
    ADD COLUMN "PurchaseLotId" uuid NULL,
    ADD COLUMN "TerminalId" uuid NULL;

ALTER TABLE "sales"
    ADD COLUMN "TerminalId" uuid NULL,
    ADD COLUMN "SellerUserId" uuid NULL,
    ADD COLUMN "SaleMode" varchar(20) NOT NULL DEFAULT 'PaidNow',
    ADD COLUMN "CreditDays" integer NULL,
    ADD COLUMN "DueDate" timestamp NULL,
    ADD COLUMN "DeliveryCharge" numeric(18,2) NOT NULL DEFAULT 0,
    ADD COLUMN "ExtraCharge" numeric(18,2) NOT NULL DEFAULT 0,
    ADD COLUMN "Status" varchar(20) NOT NULL DEFAULT 'Completed';

ALTER TABLE "sale_items"
    ADD COLUMN "ProductionBatchId" uuid NULL,
    ADD COLUMN "IsGift" boolean NOT NULL DEFAULT false,
    ADD COLUMN "IsSample" boolean NOT NULL DEFAULT false,
    ADD COLUMN "CostSnapshot" numeric(18,4) NULL;

-- ── New tables ───────────────────────────────────────────────────────────────

CREATE TABLE "raw_materials" (
    "Id" uuid PRIMARY KEY,
    "TenantId" uuid NOT NULL,
    "Name" varchar(200) NOT NULL,
    "Category" varchar(100) NULL,
    "Unit" varchar(20) NOT NULL,
    "ReorderLevel" numeric(18,3) NOT NULL DEFAULT 0,
    "IsActive" boolean NOT NULL DEFAULT true,
    "CreatedAt" timestamp NOT NULL,
    "UpdatedAt" timestamp NULL,
    UNIQUE ("TenantId", "Name")
);

CREATE TABLE "recipes" (
    "Id" uuid PRIMARY KEY,
    "TenantId" uuid NOT NULL,
    "ProductId" uuid NOT NULL REFERENCES "Products"("Id") ON DELETE CASCADE,
    "Version" integer NOT NULL DEFAULT 1,
    "IsActiveVersion" boolean NOT NULL DEFAULT true,
    "StandardYield" numeric(18,4) NOT NULL DEFAULT 0,
    "PackagingCost" numeric(18,4) NOT NULL DEFAULT 0,
    "LabourHours" numeric(18,4) NOT NULL DEFAULT 0,
    "LabourRate" numeric(18,4) NOT NULL DEFAULT 0,
    "ElectricityHours" numeric(18,4) NOT NULL DEFAULT 0,
    "ElectricityRate" numeric(18,4) NOT NULL DEFAULT 0,
    "OverheadPercent" numeric(18,4) NOT NULL DEFAULT 0,
    "SalesExpensePercent" numeric(18,4) NOT NULL DEFAULT 0,
    "MarketingExpensePercent" numeric(18,4) NOT NULL DEFAULT 0,
    "MakingProcess" varchar(4000) NULL,
    "Notes" varchar(2000) NULL,
    "CalculatedBatchCost" numeric(18,4) NOT NULL DEFAULT 0,
    "CalculatedUnitCost" numeric(18,4) NOT NULL DEFAULT 0,
    "GrossMarginPercent" numeric(18,4) NOT NULL DEFAULT 0,
    "CreatedAt" timestamp NOT NULL,
    "UpdatedAt" timestamp NULL
);
CREATE INDEX ON "recipes" ("TenantId", "ProductId", "IsActiveVersion");

CREATE TABLE "recipe_items" (
    "Id" uuid PRIMARY KEY,
    "TenantId" uuid NOT NULL,
    "RecipeId" uuid NOT NULL REFERENCES "recipes"("Id") ON DELETE CASCADE,
    "RawMaterialId" uuid NOT NULL REFERENCES "raw_materials"("Id"),
    "QuantityRequired" numeric(18,4) NOT NULL,
    "Unit" varchar(20) NOT NULL,
    "CreatedAt" timestamp NOT NULL,
    "UpdatedAt" timestamp NULL
);
CREATE INDEX ON "recipe_items" ("TenantId", "RecipeId");

CREATE TABLE "purchase_lots" (
    "Id" uuid PRIMARY KEY,
    "TenantId" uuid NOT NULL,
    "SupplierId" uuid NOT NULL REFERENCES "Suppliers"("Id"),
    "PurchaseDate" timestamp NOT NULL,
    "InvoiceNumber" varchar(100) NULL,
    "TaxAmount" numeric(18,2) NOT NULL DEFAULT 0,
    "DeliveryCharge" numeric(18,2) NOT NULL DEFAULT 0,
    "PaidBy" varchar(200) NULL,
    "TotalAmount" numeric(18,2) NOT NULL DEFAULT 0,
    "CreatedByUserId" uuid NOT NULL,
    "CreatedAt" timestamp NOT NULL,
    "UpdatedAt" timestamp NULL
);
CREATE INDEX ON "purchase_lots" ("TenantId", "PurchaseDate");

CREATE TABLE "purchase_lot_items" (
    "Id" uuid PRIMARY KEY,
    "TenantId" uuid NOT NULL,
    "PurchaseLotId" uuid NOT NULL REFERENCES "purchase_lots"("Id") ON DELETE CASCADE,
    "RawMaterialId" uuid NOT NULL REFERENCES "raw_materials"("Id"),
    "Quantity" numeric(18,4) NOT NULL,
    "Unit" varchar(20) NOT NULL,
    "LineAmount" numeric(18,4) NOT NULL,
    "BaseUnitCost" numeric(18,4) NOT NULL,
    "AllocatedTax" numeric(18,4) NOT NULL DEFAULT 0,
    "AllocatedDelivery" numeric(18,4) NOT NULL DEFAULT 0,
    "LandedUnitCost" numeric(18,4) NOT NULL DEFAULT 0,
    "QuantityRemaining" numeric(18,4) NOT NULL,
    "ExpiryDate" timestamp NULL,
    "CreatedAt" timestamp NOT NULL,
    "UpdatedAt" timestamp NULL
);
CREATE INDEX ON "purchase_lot_items" ("TenantId", "RawMaterialId");

CREATE TABLE "terminals" (
    "Id" uuid PRIMARY KEY,
    "TenantId" uuid NOT NULL,
    "Name" varchar(200) NOT NULL,
    "Type" varchar(30) NOT NULL,
    "Location" varchar(300) NULL,
    "PartnerName" varchar(200) NULL,
    "EventStartDate" timestamp NULL,
    "EventEndDate" timestamp NULL,
    "IsActive" boolean NOT NULL DEFAULT true,
    "CreatedAt" timestamp NOT NULL,
    "UpdatedAt" timestamp NULL,
    UNIQUE ("TenantId", "Name")
);

CREATE TABLE "production_batches" (
    "Id" uuid PRIMARY KEY,
    "TenantId" uuid NOT NULL,
    "ProductId" uuid NOT NULL REFERENCES "Products"("Id"),
    "BatchCode" varchar(50) NOT NULL,
    "RecipeId" uuid NULL REFERENCES "recipes"("Id"),
    "ActualYield" numeric(18,4) NOT NULL DEFAULT 0,
    "ManufactureDate" timestamp NOT NULL,
    "ExpiryDate" timestamp NULL,
    "UnitCostSnapshot" numeric(18,4) NOT NULL DEFAULT 0,
    "TotalBatchCost" numeric(18,4) NOT NULL DEFAULT 0,
    "ProducedByUserId" uuid NULL,
    "Notes" varchar(2000) NULL,
    "QuantityAvailable" numeric(18,4) NOT NULL DEFAULT 0,
    "Status" varchar(30) NOT NULL DEFAULT 'InProduction',
    "CreatedAt" timestamp NOT NULL,
    "UpdatedAt" timestamp NULL,
    UNIQUE ("TenantId", "BatchCode")
);
CREATE INDEX ON "production_batches" ("TenantId", "ProductId");
CREATE INDEX ON "production_batches" ("TenantId", "ExpiryDate");

CREATE TABLE "stock_allocations" (
    "Id" uuid PRIMARY KEY,
    "TenantId" uuid NOT NULL,
    "TerminalId" uuid NOT NULL REFERENCES "terminals"("Id"),
    "AllocatedAt" timestamp NOT NULL,
    "AllocatedByUserId" uuid NOT NULL,
    "Notes" varchar(1000) NULL,
    "CreatedAt" timestamp NOT NULL,
    "UpdatedAt" timestamp NULL
);
CREATE INDEX ON "stock_allocations" ("TenantId", "TerminalId");

CREATE TABLE "stock_allocation_lines" (
    "Id" uuid PRIMARY KEY,
    "TenantId" uuid NOT NULL,
    "StockAllocationId" uuid NOT NULL REFERENCES "stock_allocations"("Id") ON DELETE CASCADE,
    "ProductionBatchId" uuid NOT NULL REFERENCES "production_batches"("Id"),
    "QuantityAllocated" numeric(18,4) NOT NULL DEFAULT 0,
    "QuantitySold" numeric(18,4) NOT NULL DEFAULT 0,
    "QuantityReturned" numeric(18,4) NOT NULL DEFAULT 0,
    "QuantityWasted" numeric(18,4) NOT NULL DEFAULT 0,
    "QuantityAtTerminal" numeric(18,4) NOT NULL DEFAULT 0,
    "CreatedAt" timestamp NOT NULL,
    "UpdatedAt" timestamp NULL
);
CREATE INDEX ON "stock_allocation_lines" ("TenantId", "ProductionBatchId");

CREATE TABLE "terminal_sessions" (
    "Id" uuid PRIMARY KEY,
    "TenantId" uuid NOT NULL,
    "TerminalId" uuid NOT NULL REFERENCES "terminals"("Id"),
    "BusinessDate" date NOT NULL,
    "OpenedByUserId" uuid NOT NULL,
    "OpeningFloat" numeric(18,2) NOT NULL DEFAULT 0,
    "OpenedAt" timestamp NOT NULL,
    "ClosedAt" timestamp NULL,
    "CashIn" numeric(18,2) NOT NULL DEFAULT 0,
    "CashOut" numeric(18,2) NOT NULL DEFAULT 0,
    "Withdrawals" numeric(18,2) NOT NULL DEFAULT 0,
    "ExpectedCash" numeric(18,2) NOT NULL DEFAULT 0,
    "CountedCash" numeric(18,2) NULL,
    "Difference" numeric(18,2) NULL,
    "ClosingNote" varchar(1000) NULL,
    "Status" varchar(20) NOT NULL DEFAULT 'Open',
    "CreatedAt" timestamp NOT NULL,
    "UpdatedAt" timestamp NULL
);
CREATE INDEX ON "terminal_sessions" ("TenantId", "TerminalId", "BusinessDate");

CREATE TABLE "expenses" (
    "Id" uuid PRIMARY KEY,
    "TenantId" uuid NOT NULL,
    "TerminalId" uuid NULL REFERENCES "terminals"("Id") ON DELETE SET NULL,
    "Scope" varchar(20) NOT NULL DEFAULT 'Common',
    "Category" varchar(100) NOT NULL,
    "Amount" numeric(18,2) NOT NULL,
    "ExpenseDate" timestamp NOT NULL,
    "PaidBy" varchar(200) NULL,
    "Notes" varchar(1000) NULL,
    "Classification" varchar(20) NOT NULL DEFAULT 'Opex',
    "CreatedByUserId" uuid NOT NULL,
    "CreatedAt" timestamp NOT NULL,
    "UpdatedAt" timestamp NULL
);
CREATE INDEX ON "expenses" ("TenantId", "ExpenseDate");

CREATE TABLE "credit_receivables" (
    "Id" uuid PRIMARY KEY,
    "TenantId" uuid NOT NULL,
    "SaleId" uuid NOT NULL UNIQUE REFERENCES "sales"("Id"),
    "CustomerId" uuid NULL REFERENCES "Customers"("Id") ON DELETE SET NULL,
    "OriginalAmount" numeric(18,2) NOT NULL DEFAULT 0,
    "CollectedAmount" numeric(18,2) NOT NULL DEFAULT 0,
    "Balance" numeric(18,2) NOT NULL DEFAULT 0,
    "DueDate" timestamp NULL,
    "Status" varchar(30) NOT NULL DEFAULT 'Open',
    "WrittenOffAmount" numeric(18,2) NOT NULL DEFAULT 0,
    "WriteOffReason" varchar(1000) NULL,
    "CreatedAt" timestamp NOT NULL,
    "UpdatedAt" timestamp NULL
);
CREATE INDEX ON "credit_receivables" ("TenantId", "Status");

-- ── Foreign keys deferred to the end (columns added above via ALTER) ────────
ALTER TABLE "Users"
    ADD CONSTRAINT "FK_Users_Terminals_PrimaryTerminalId"
    FOREIGN KEY ("PrimaryTerminalId") REFERENCES "terminals"("Id") ON DELETE SET NULL;

ALTER TABLE "sales"
    ADD CONSTRAINT "FK_sales_Terminals_TerminalId"
    FOREIGN KEY ("TerminalId") REFERENCES "terminals"("Id");

ALTER TABLE "inventory_ledger"
    ADD CONSTRAINT "FK_inventory_ledger_Products_ProductId"
        FOREIGN KEY ("ProductId") REFERENCES "Products"("Id"),
    ADD CONSTRAINT "FK_inventory_ledger_RawMaterials_RawMaterialId"
        FOREIGN KEY ("RawMaterialId") REFERENCES "raw_materials"("Id"),
    ADD CONSTRAINT "FK_inventory_ledger_Terminals_TerminalId"
        FOREIGN KEY ("TerminalId") REFERENCES "terminals"("Id");
