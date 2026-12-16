# NoshDesk ↔ BoutiquePOS Entity Mapping (Day 1)

| BoutiquePOS | NoshDesk | Action | Notes |
|---|---|---|---|
| Tenant | Business/Tenant | **Reuse** | + Currency, LogoUrl, ReceiptFooterText |
| User | User | **Extend** | Role enum converted (see below); + PinHash, PrimaryTerminalId |
| Category | Category | **Reuse** | unchanged |
| Brand | (internal only) | **Retain, hidden** | still works; not shown in NoshDesk nav/UI per spec §9 |
| Product | Product | **Extend** | + ProductType, SellingUnit, SellingPrice, ManualCost, NetWeight, LowStockThreshold, HasExpiry, DefaultShelfLifeDays, ImageUrl |
| ProductVariant | Product variant / internal SKU | **Retain if useful** | kept fully working; NoshDesk UI never exposes "variant/size/color" boutique language |
| Supplier | Supplier/Vendor | **Reuse** | unchanged; now also referenced by PurchaseLot |
| PO / GRN (PurchaseOrder / GoodsReceipt) | Purchase Lot workflow | **Adapt** | New `PurchaseLot`/`PurchaseLotItem` entities modelled on the PO/GRN header+line shape, but purpose-built for the "Record Purchase" flow (vendor, invoice, tax/delivery proration → landed cost) rather than a multi-status PO approval pipeline. Old PurchaseOrder/GoodsReceipt code is untouched and still works for any boutique data. |
| InventoryLedger | Inventory Ledger | **Extend** | Same table, extended with nullable ProductId/RawMaterialId/BatchId/PurchaseLotId/TerminalId/ReferenceType + new MovementType values. Single ledger for both boutique and NoshDesk movements. |
| Sale / SaleItem | Sale / SaleItem | **Extend** | + TerminalId, SellerUserId, SaleMode, CreditDays, DueDate, DeliveryCharge, ExtraCharge, Status (Sale); + ProductionBatchId, IsGift, IsSample, CostSnapshot (SaleItem) |
| PaymentSplit | Split Payment | **Reuse** | unchanged |
| Returns (SaleReturn etc.) | Sale Return | **Reuse later** | untouched; Day 2/3 will decide if NoshDesk return flow needs extension |
| Integrations (Shopify/WooCommerce) | — | **Hide/defer** | code retained, not exposed in NoshDesk nav |
| *(none — new)* | RawMaterial | **New** | material master; stock always derived |
| *(none — new)* | Recipe / RecipeItem | **New** | BOM + cost model for FreshlyMade products |
| *(none — new)* | ProductionBatch | **New** | one production run; source of finished stock |
| *(none — new)* | Terminal | **New** | Central Warehouse + selling channels |
| *(none — new)* | StockAllocation / StockAllocationLine | **New** | Central → Terminal stock movement + reconciliation |
| *(none — new)* | TerminalSession | **New** | cash session schema (Day 3 workflow) |
| *(none — new)* | Expense | **New** | operating expense (COGS/OPEX) |
| *(none — new)* | CreditReceivable | **New** | credit-sale balance tracking |

## Role hierarchy conversion

| BoutiquePOS `UserRole` | NoshDesk `UserRole` | Notes |
|---|---|---|
| `SuperAdmin` | `SuperAdmin` | unchanged — platform role |
| `BoutiqueOwner` | `Owner` | |
| `StoreManager` | `Manager` | |
| `Cashier` | `Salesperson` | |
| *(none)* | `Board` | **new** — sits above Owner, per RFP/Board Training and the Feature Catalogue's Role & Access Matrix (Board has approval/list/danger-zone controls Owner does not) |

Every reference to the old role strings was updated in place rather than left dangling:
`PolicyNames`/`Program.cs` authorization policies, `Auth_Register_Handler`, and the
tenant self-provisioning handler (`Tenant selfprovision handler.cs`) — see
`docs/KNOWN_GAPS_AND_CLARIFICATIONS.md` item 2 for the one data-migration risk this
conversion carries on a database that already has rows.

## Navigation / terminology mapping

| BoutiquePOS nav label | NoshDesk nav label |
|---|---|
| "Product Master" | "Business Setup → Products" |
| "Brands" | *(hidden)* |
| Boutique/fashion Product fields (Size, Color) | *(hidden — internal only via ProductVariant)* |
| "Suppliers" | *(kept internal — feeds Purchase Lot vendor selection)* |
| "Purchasing" (Purchase Orders) | *(kept internal — Day 1 "Record Purchase" UI not yet built, see Known Gaps)* |
| "Integrations" (Shopify/WooCommerce) | *(hidden)* |
| — | **new**: "Business Setup → Sales Terminals", "Business Setup → Team", "Operations → Inventory → Raw Materials", "Product → Recipe" tab |
