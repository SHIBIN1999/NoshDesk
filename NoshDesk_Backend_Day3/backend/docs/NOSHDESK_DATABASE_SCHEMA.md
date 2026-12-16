# NoshDesk Database Schema (Day 1)

See `docs/migrations/` for the actual DDL/migration generation instructions. This
document is the human-readable schema reference required by the Day 1 spec.

## Entity list

### Reused / extended from BoutiquePOS (unchanged table names)

| Entity | Table | Day 1 change |
|---|---|---|
| Tenant | `Tenants` | + `Currency`, `LogoUrl`, `ReceiptFooterText` |
| User | `Users` | + `PinHash`, `PrimaryTerminalId` (FK → `terminals`); `Role` enum values converted (see Entity Mapping) |
| Category | `Categories` | unchanged |
| Brand | `Brands` | unchanged (retained internally; not shown as NoshDesk-facing terminology) |
| Product | `Products` | + `ProductType`, `SellingUnit`, `SellingPrice`, `ManualCost`, `NetWeight`, `LowStockThreshold`, `HasExpiry`, `DefaultShelfLifeDays`, `ImageUrl` |
| ProductVariant | `ProductVariants` | unchanged (retained internally per spec — "may remain internally") |
| InventoryLedger | `inventory_ledger` | `ProductVariantId` now nullable; + `ProductId`, `RawMaterialId`, `ReferenceType`, `BatchId`, `PurchaseLotId`, `TerminalId`; `MovementType` enum extended (see below) |
| Sale | `sales` | + `TerminalId`, `SellerUserId`, `SaleMode`, `CreditDays`, `DueDate`, `DeliveryCharge`, `ExtraCharge`, `Status` |
| SaleItem | `sale_items` | + `ProductionBatchId`, `IsGift`, `IsSample`, `CostSnapshot` |
| Supplier / SupplierContact | `Suppliers` / `SupplierContacts` | unchanged — referenced by `purchase_lots.SupplierId` |

### New NoshDesk tables

| Entity | Table | Purpose |
|---|---|---|
| RawMaterial | `raw_materials` | Material master. Stock is **never** a column here — always derived (see Stock ledger strategy). |
| Recipe | `recipes` | BOM + cost model for a FreshlyMade Product. `IsActiveVersion` flag supports future multi-version history. |
| RecipeItem | `recipe_items` | Raw-material line within a Recipe. |
| PurchaseLot | `purchase_lots` | One "Record Purchase" event (header). |
| PurchaseLotItem | `purchase_lot_items` | Raw-material line within a PurchaseLot; `QuantityRemaining` decrements as consumed. |
| ProductionBatch | `production_batches` | One production run; source of finished stock at Central Warehouse. |
| Terminal | `terminals` | Central Warehouse + selling channels (Online/PopUp/OwnStore/Partner/Aggregator). |
| StockAllocation | `stock_allocations` | Header: one "send stock to a Terminal" event. |
| StockAllocationLine | `stock_allocation_lines` | Line: batch + Allocated/Sold/Returned/Wasted/AtTerminal quantities. |
| TerminalSession | `terminal_sessions` | Cash session open/close (schema only — full workflow is Day 3). |
| Expense | `expenses` | Operating expense (COGS/OPEX classified; raw-material purchases are explicitly *not* Expenses). |
| CreditReceivable | `credit_receivables` | Amount owed on a Credit-mode Sale. |

## Relationships (Day 1)

```
Tenant 1──* User, Category, Product, RawMaterial, Terminal, PurchaseLot, ProductionBatch,
            StockAllocation, TerminalSession, Expense, CreditReceivable  (all TenantId FK)

Product 1──* Recipe (IsActiveVersion=true at most one "current")
Recipe  1──* RecipeItem *──1 RawMaterial

Supplier 1──* PurchaseLot 1──* PurchaseLotItem *──1 RawMaterial

Product 1──* ProductionBatch *──0..1 Recipe
ProductionBatch 1──* StockAllocationLine  (via StockAllocation 1──* StockAllocationLine)
Terminal 1──* StockAllocation

Sale *──0..1 Terminal
Sale 1──* SaleItem  (SaleItem *──0..1 ProductionBatch)
Sale 1──0..1 CreditReceivable  (only when SaleMode = Credit)

InventoryLedger: polymorphic — nullable FKs to ProductVariant / Product / RawMaterial /
                 Terminal, plus a loosely-typed (ReferenceId, ReferenceType) pointer to
                 whichever source record (StockEntry, ProductionBatch, PurchaseLot,
                 StockAllocation, Sale, ...) caused the movement — same pattern
                 BoutiquePOS already used for ReferenceId, extended with ReferenceType
                 now that it spans many more source entity kinds.
```

## Indexes / unique constraints

- `raw_materials`: unique (`TenantId`, `Name`)
- `terminals`: unique (`TenantId`, `Name`)
- `production_batches`: unique (`TenantId`, `BatchCode`); index (`TenantId`,`ProductId`); index (`TenantId`,`ExpiryDate`)
- `credit_receivables`: unique (`SaleId`) — one receivable per credit sale; index (`TenantId`,`Status`)
- `recipes`: index (`TenantId`,`ProductId`,`IsActiveVersion`) — fast "give me the active recipe for this product" lookup
- `inventory_ledger`: index (`TenantId`,`ProductVariantId`), (`TenantId`,`ProductId`), (`TenantId`,`RawMaterialId`), (`TenantId`,`OccurredAt`), (`TenantId`,`TerminalId`)
- All other new tables: at minimum an index on (`TenantId`, <most common filter column>), following the existing BoutiquePOS convention (see `InventoryLedgerConfiguration` as the original template).

## Decimal fields for money

Every money/quantity field uses Postgres `numeric`, never `float`/`double`, matching the
existing BoutiquePOS convention (e.g. `Sale.GrandTotal numeric(18,2)`):

- Currency amounts (`SellingPrice`, `ManualCost`, `TaxAmount`, `Amount`, `Balance`, etc.): `numeric(18,2)`
- Fine-grained quantities/costs that need more precision (recipe quantities, landed unit
  cost, batch yields — anything that can be a fractional gram/ml or a per-unit cost
  computed by dividing a batch cost by a yield): `numeric(18,4)`
- `Product.NetWeight` / `LowStockThreshold` / raw material `ReorderLevel`: `numeric(18,3)`

One deliberate exception, documented as a known gap rather than silently done:
`InventoryLedger.QuantityBefore/QuantityChange/QuantityAfter` remain `int` (unchanged
from BoutiquePOS) on Day 1 to avoid breaking six existing handlers that read them as
`int`. See `docs/KNOWN_GAPS_AND_CLARIFICATIONS.md` item 3 — flagged as required
`decimal` work before Day 2 fractional-quantity ledger movements go live.

## Stock ledger strategy

Two independent "never store an editable stock number" derivations, both **new** for
NoshDesk and both following the same principle as BoutiquePOS's existing
`InventoryStock`-derived-from-`InventoryLedger` approach:

1. **Raw material stock** = `SUM(purchase_lot_items.QuantityRemaining)` across all lots
   for that material. `RawMaterial` itself has no stock column.
2. **Finished product stock at Central** = `ProductionBatch.QuantityAvailable`, decremented
   by `AllocationOut`/`Sale` ledger movements. **Stock at a Terminal** =
   `StockAllocationLine.QuantityAtTerminal`, maintained under the invariant `Allocated =
   Sold + Returned + Wasted + AtTerminal` (documented on the entity; not yet DB-enforced —
   see Known Gaps item 6).

Both derivations are additionally recorded, movement-by-movement, in the shared
`inventory_ledger` table (extended with the new `MovementType` values:
`PurchaseReceipt`, `RawMaterialWaste`, `ProductionConsumption`, `ProductionOutput`,
`AllocationOut`, `AllocationIn`, `ReturnToCentral`, `TerminalWaste`, `TransferOut`,
`TransferIn`, alongside the original `StockEntry`/`Adjustment`/`Sale`/`SaleReturn`/
`Exchange`/`GoodsReceipt` values) — this is the single audit trail for both the boutique
variant-based flow and the new NoshDesk product/raw-material flow.

---

# Day 2 Addendum

**No schema changes were required for Day 2.** Every table, column, and relationship
Day 2's business logic needed (`RawMaterial`, `PurchaseLot`/`PurchaseLotItem`, `Recipe`/
`RecipeItem`, `ProductionBatch`, `Terminal`, `StockAllocation`/`StockAllocationLine`,
and the extended `InventoryLedger`) was already created on Day 1 specifically to support
this chain — see the Day 1 schema doc's "Stock ledger strategy" section, which already
described the Purchase → Recipe → Batch → Allocation flow this schema was built for.

Day 2 only *used* the schema: no migration was generated or applied for Day 2 (confirm
via `git log` on `BoutiquePOS.Infrastructure/Migrations/` — the only Day 2 backend
commits touch `Features/`, `Controllers/`, and `Persistence/Seed/`, never `Migrations/`).
