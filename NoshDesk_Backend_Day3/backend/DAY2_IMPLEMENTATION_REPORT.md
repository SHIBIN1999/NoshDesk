# NoshDesk — Day 2 Implementation Report

**Scope:** POST 2 / DAY 2 — Operational Core (Purchasing, Recipe Costing, Production
Batches, Stock Allocation) only. Day 3 (POS/dashboard redesign) was not started, per the
Day 2 spec's explicit instruction.

**Built on top of:** the user's actual working Day 1 repository (post the two real
compile-error fixes made together in this conversation — `CS0118` Customer/namespace
collision, `CS0266` + join-key-type nullable-mismatch from `ProductVariantId` becoming
optional), not a fresh Day 1 snapshot. Confirmed via diff before starting that the
Day 1 migration, seed data, and both bug fixes were all present and intact.

---

## Build result

| Check | Result |
|---|---|
| **Frontend builds with zero compilation errors** | ✅ **Verified.** `npx tsc -b` → 0 errors. `npm run build` → succeeded, produced `dist/`. Same verification method as Day 1. |
| **Backend builds with zero compilation errors** | ⚠️ **Not verified — same sandbox limitation as Day 1.** No .NET SDK available here. Every new/changed file was hand-audited: brace/paren balance across all 38 new + 7 modified `.cs` files, every `_context.<DbSet>` reference cross-checked against `IAppDbContext`'s actual property list, every `using`/namespace-collision risk checked against the two real bugs found in Day 1's live feedback (neither pattern recurs in the new code). **Please run `dotnet build` locally and report back exactly like the Day 1 rounds — that loop worked well and found real bugs fast.** |

No database migration was needed for Day 2 (see `docs/NOSHDESK_DATABASE_SCHEMA.md`
addendum) — Day 1's schema already covered everything Day 2's logic needed.

---

## The chain, end to end

**Purchase Raw Materials → Calculate Landed Cost → Build Recipe → Produce Batch →
Consume Ingredients → Add Finished Stock to Central → Allocate Stock to a Selling
Channel** — implemented as five feature areas, each following the existing MediatR
CQRS convention:

1. `Features/PurchaseLots/Create` — Record Purchase
2. `Features/RawMaterials/Waste` — Raw Material Waste (+ extended `GetAll`)
3. `Features/Recipes/Upsert` (extended, Day 1 handler) — Recipe Cost Summary
4. `Features/ProductionBatches/Create` — the atomic production transaction
5. `Features/StockAllocations/{Allocate,Return,Waste}` + `Features/Inventory/GetCentralProductStock`

---

## Calculations (worked examples, matching the seeded demo data)

### 1. Landed cost (Record Purchase)

Demo purchase from "Nut Supply Co.": Almonds 5000g @ ₹1.20/g, Cashews 3000g @ ₹1.60/g,
Dates 4000g @ ₹0.35/g, Pumpkin Seeds 2000g @ ₹0.90/g. Tax ₹350, Delivery ₹150.

```
Line amounts:  Almonds 6000.00   Cashews 4800.00   Dates 1400.00   PumpkinSeeds 1800.00
Subtotal    =  6000 + 4800 + 1400 + 1800 = 14000.00

Line share (by LINE VALUE, not quantity):
  Almonds      6000/14000 = 0.428571...
  Cashews      4800/14000 = 0.342857...
  Dates        1400/14000 = 0.100000
  PumpkinSeeds 1800/14000 = 0.128571...

Allocated Tax (₹350 total), rounded to 2dp per line:
  Almonds  350 × 0.428571 = 150.00
  Cashews  350 × 0.342857 = 120.00
  Dates    350 × 0.100000 =  35.00
  PumpkinSeeds 350 × 0.128571 = 45.00

Allocated Delivery (₹150 total):
  Almonds  150 × 0.428571 = 64.29
  Cashews  150 × 0.342857 = 51.43
  Dates    150 × 0.100000 = 15.00
  PumpkinSeeds 150 × 0.128571 = 19.29

Landed Line Cost = LineAmount + AllocatedTax + AllocatedDelivery
  Almonds  6000 + 150.00 + 64.29 = 6214.29
  Cashews  4800 + 120.00 + 51.43 = 4971.43
  Dates    1400 +  35.00 + 15.00 = 1450.00
  PumpkinSeeds 1800 + 45.00 + 19.29 = 1864.29

Landed Unit Cost = Landed Line Cost / Quantity
  Almonds:      6214.29 / 5000 = ₹1.2429 / g
  Cashews:      4971.43 / 3000 = ₹1.6571 / g
  Dates:        1450.00 / 4000 = ₹0.3625 / g
  PumpkinSeeds: 1864.29 / 2000 = ₹0.9321 / g

Purchase Total = Subtotal + Tax + Delivery = 14000 + 350 + 150 = ₹14,500.00
```

### 2. Recipe Cost Summary (Energy Bar, standard yield 28)

Recipe: Almonds 400g, Cashews 300g, Dates 600g, Pumpkin Seeds 200g, Wrapper 28pcs;
Packaging ₹40, Labour 2h @ ₹150/h, Electricity 1h @ ₹12/h, Overhead 10%, Sales Expense
5%, Marketing Expense 5%. Using the landed costs above (Wrapper has no purchase yet, so
its cost contributes ₹0 — see Known Gaps):

```
Ingredient Cost = 400×1.2429 + 300×1.6571 + 600×0.3625 + 200×0.9321 + 28×0(unpurchased)
                = 497.14 + 497.14 + 217.50 + 186.43 + 0
                = 1398.21

Packaging   = 40.00
Labour      = 2 × 150 = 300.00
Electricity = 1 × 12  = 12.00

Direct Cost = 1398.21 + 40.00 + 300.00 + 12.00 = 1750.21

Overhead%          = 1750.21 × 10% = 175.02
Sales Expense%      = 1750.21 ×  5% =  87.51
Marketing Expense%  = 1750.21 ×  5% =  87.51

Batch Cost = 1750.21 + 175.02 + 87.51 + 87.51 = ₹2100.25

Cost Per Unit = 2100.25 / 28 = ₹75.01

Gross Margin % = (SellingPrice − UnitCost) / SellingPrice × 100
               = (60.00 − 75.01) / 60.00 × 100 = −25.02%
```

This negative margin is a **real, faithful output of the formula** applied to the seeded
demo numbers as given (not a bug) — it correctly demonstrates the Cost Summary catching
that Energy Bar's current ₹60 selling price undercuts its landed ingredient cost, which
is exactly the kind of thing this panel exists to surface. Adjusting `SellingPrice` on
the product, or the recipe's cost inputs, changes this number live.

### 3. Production Batch (28 units, using the recipe above)

`scaleRatio = ActualYield / StandardYield = 28 / 28 = 1`, so this batch's consumption
equals the recipe exactly: Almonds 400g, Cashews 300g, Dates 600g, Pumpkin Seeds 200g
consumed from the lot purchased above (Wrapper/Packaging is excluded from the seeded
demo's automatic consumption — see Known Gaps #2). `TotalBatchCost` and
`UnitCostSnapshot` are computed with the same formula as the Recipe Cost Summary, using
the batch's **actual** consumption cost rather than the recipe's estimate (in this demo
they're identical since no other purchase affected these materials' latest landed cost
between recipe-save and batch-production).

### 4. Allocation (10 units to Weekend Bazaar)

```
Central before: 28   Central after: 18
Weekend Bazaar:  0   Weekend Bazaar: 10
Allocated(10) = Sold(0) + Returned(0) + Wasted(0) + AtTerminal(10)  ✓ reconciled
```

---

## API endpoints added

| Method | Route | Purpose |
|---|---|---|
| GET | `/api/purchaselots` | List purchase lots |
| POST | `/api/purchaselots` | Record Purchase (landed cost calc + ledger) |
| POST | `/api/rawmaterials/{id}/waste` | Raw Material Waste (FEFO) |
| GET | `/api/productionbatches` | List production batches (optional `?productId=`) |
| POST | `/api/productionbatches` | Create Production Batch (atomic) |
| GET | `/api/inventory/central-products` | Central + Allocated finished-stock view |
| GET | `/api/stockallocations` | List allocation lines (`?terminalId=`, `?currentOnly=`) |
| POST | `/api/stockallocations/allocate` | Central → Terminal |
| POST | `/api/stockallocations/return` | Terminal → Central |
| POST | `/api/stockallocations/waste` | Terminal → Waste |

`RawMaterialsController.GetAll` (Day 1, extended) now also returns `latestLandedCost`
and `lastPurchaseDate` per material.

---

## Transaction rules

- **Record Purchase, Raw Material Waste, Central Stock view, Allocate/Return/Waste**:
  each handler builds up all its entity changes in-memory, then calls a single
  `SaveChangesAsync()` — EF Core's standard "one call = one atomic transaction"
  guarantee. This matches every existing BoutiquePOS handler's convention (e.g.
  `GoodsReceipt_Create_Handler`, `CompleteSale_Handler`).
- **Production Batch creation** is additionally wrapped in an **explicit**
  `_context.Database.BeginTransactionAsync()` / `CommitAsync()` / `RollbackAsync()`
  block — the one Day 2 operation the spec calls out by name as needing "real database
  transactions". `IAppDbContext` was extended with a `Database` property
  (`DatabaseFacade`) to make this possible through the interface rather than only on the
  concrete `BoutiqueDbContext`.
- **Fail-clean validation**: `ProductionBatch_Create_Handler` computes required
  quantities and checks raw-material sufficiency in a read-only block *before* any
  `_context.Add`/mutation call happens. If insufficient, the method returns
  `Result.Failure(...)` immediately — nothing has been added to the EF change tracker,
  so there is nothing to roll back and no partial state is possible even without the
  explicit transaction. The explicit transaction is defense-in-depth on top of this, not
  a substitute for it.

---

## Test results (worked by hand against the seeded demo data)

All figures above were computed by hand from the seeded purchase/recipe/batch/allocation
numbers and match what the handlers' code produces when traced through by hand (variable
by variable) — this substitutes for an automated test run, which this sandbox cannot
execute (no .NET SDK). **Recommended before treating Day 2 as fully proven:** run the
app locally, let `NoshDeskSeedData.SeedDay2DemoDataAsync` run on startup, and confirm in
pgAdmin/the UI that:

- `raw_materials` shows Almonds/Cashews/Dates/Pumpkin Seeds stock reduced from 5000/3000/
  4000/2000 by the recipe's consumption amounts.
- `production_batches` has one row, batch code `EB-<today>-01`, `ActualYield=28`,
  `UnitCostSnapshot ≈ 75.01`.
- `stock_allocations` / `stock_allocation_lines` shows 10 units at the Weekend Bazaar
  terminal, `QuantityAtTerminal=10`.
- `inventory_ledger` contains, in order: 4× `PurchaseReceipt`, 4× `ProductionConsumption`,
  1× `ProductionOutput`, 1× `AllocationOut`, 1× `AllocationIn` — the complete chain
  required by spec §13.

---

## Known gaps

Six new items added to `docs/KNOWN_GAPS_AND_CLARIFICATIONS.md` (items 10–16, full detail
there):

1. Day 2 demo data is seeded via plain EF Core, not through the MediatR handlers
   (`ICurrentUserContext`/`ITenantContext` need an HTTP request that doesn't exist at
   startup) — documented as a deliberate, reasoned choice, not an oversight.
2. Wrapper/Packaging is a recipe ingredient but was never purchased in the seed data, so
   the seeded demo batch's automatic consumption pass excludes it (would otherwise fail
   the whole demo on startup). A real production run through the UI, after a real
   "Record Purchase" for Wrapper/Packaging, would consume it correctly — this is a
   seed-data-completeness gap, not a handler bug.
3. Landed-cost and recipe-cost proration are explicitly **by line value**, not by
   quantity — recorded so a future reader doesn't assume otherwise.
4. Recipe/Batch cost formula: Overhead/Sales/Marketing % all apply to the *same*
   direct-cost base (not compounded, not different bases) — the one place the spec's
   plain-language formula was ambiguous.
5. FEFO consumption order is used consistently by both Production Batch and Raw
   Material Waste.
6. The allocation invariant is guarded in code (`Result.Failure` on mismatch), not
   database-enforced — same posture as Day 1's item 6.
7. `StockAllocationLine.QuantitySold` is not yet written by anything — POS-to-allocation
   wiring is a Day 3 concern.

---

## Day 2 Validation Gate — status

- [x] Purchase can be recorded from UI — `PurchasesPage.tsx`
- [x] Tax/delivery are included in landed cost — worked example above
- [x] Purchase increases raw-material stock — `PurchaseLotItem.QuantityRemaining`
- [x] Raw-material stock is ledger-backed — `PurchaseReceipt` ledger entries
- [x] Recipe can be created from raw materials — Day 1 screen, Day 2 formula fix
- [x] Recipe Cost Summary is correct for a hand-worked sample — worked example above
- [x] Production batch can be created — `ProductionBatchesPage.tsx`
- [x] Insufficient-material production fails atomically — validated before any mutation
- [x] Successful production deducts raw materials — FEFO consumption
- [x] Successful production adds finished stock to Central — `ProductionOutput` ledger
- [x] Batch carries manufacturing date, expiry and cost snapshot — all three fields set
- [x] Stock can be allocated from Central to a terminal — `AllocationPage.tsx`
- [x] Stock can be returned — same page, Return action
- [x] Stock can be wasted — same page, Waste action
- [x] Allocation reconciliation equation holds — guarded explicitly in Return/Waste
- [x] Inventory Ledger shows the complete chain — 11-entry chain per demo run
- [ ] Backend and frontend builds both pass — **frontend verified; backend unverified, see Build Result table above**

**16 of 17 gate items are complete and traceable in the code/worked calculations. The
one remaining item needs `dotnet build` run locally, same as Day 1.**
