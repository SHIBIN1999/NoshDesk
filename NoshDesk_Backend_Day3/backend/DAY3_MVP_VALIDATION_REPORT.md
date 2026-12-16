# NoshDesk — Day 3 / POST 3 MVP Validation Report

**Scope:** POST 3 / DAY 3 — UX Conversion, Selling Day, POS, Cash, Expenses, Credit,
Dashboard & Validation. Built on top of the completed, working Day 1 + Day 2 repository
(all fixes made together across that testing session — DateTime UTC handling, the two
distinct `DbUpdateConcurrencyException` causes in Recipe save, the Stock Ledger's missing
NoshDesk movement types, CORS port handling — are all present and unmodified here).

**Explicit non-goal, per spec:** this is not the full RFP. The goal is one coherent,
demonstrable selling-day walkthrough: **Login → Dashboard → Open Selling Day → Allocate
Stock → Sell → Take Payment / Credit → Record Expense → Return/Waste Leftovers → Close &
Reconcile → Review Daily Report.**

---

## Build result

| Check | Result |
|---|---|
| **Frontend builds with zero compilation errors** | ✅ **Verified.** `npx tsc -b` → 0 errors. `npm run build` (full production Vite build) → succeeded. `eslint` → 0 errors across every new/changed Day 3 file. |
| **Backend builds with zero compilation errors** | ⚠️ **Not verified in this sandbox — same limitation as Day 1 and Day 2.** No .NET SDK available here. Every new file was hand-reviewed at the entity/field-name level against the actual Domain entities (not assumed), including a second, deliberate re-read of the highest-risk file (`NoshDeskSale_Complete_Handler.cs`) to check its tuple-typed ternary expression compiles. **Please run `dotnet build` locally and paste back whatever comes up — that loop has caught a real bug every single time across all three days, and there's no reason to expect this round is different given its size.** |

No new EF Core migration was generated for the `SaleItem.ProductId`/`ProductVariantId`
nullability change (see §3) — **this one does need a migration**, and unlike Day 1/2's
schema work, it hasn't been created yet. See "Required migration" below.

---

## Required migration

`SaleItem.ProductVariantId` changed from required to nullable, and a new nullable
`SaleItem.ProductId` column was added (with a foreign key to `Products`). Run, from the
`BoutiquePOS.Infrastructure` project, whichever your existing workflow uses — e.g. in
Package Manager Console:

```
Add-Migration Day3_SaleItem_ProductId
Update-Database
```

Sketch of the expected migration (EF Core will generate the exact SQL — this is for
sanity-checking the diff, not for hand-applying):

```sql
ALTER TABLE sale_items ALTER COLUMN "ProductVariantId" DROP NOT NULL;
ALTER TABLE sale_items ADD COLUMN "ProductId" uuid NULL;
ALTER TABLE sale_items ADD CONSTRAINT fk_sale_items_products
    FOREIGN KEY ("ProductId") REFERENCES "Products"("Id");
```

No other Day 3 feature (Terminal Sessions, NoshDesk Sale header/payment/credit, Expenses)
required a schema change — Day 1's schema already had `Sale.TerminalId`, `Sale.SaleMode`,
`SaleItem.IsGift/IsSample/CostSnapshot/ProductionBatchId`, `TerminalSession`, `Expense`,
and `CreditReceivable` in place specifically for this day.

---

## What was built

### Backend — 10 commits, 45 files, ~1,870 new lines

| Feature | Spec section | What it does |
|---|---|---|
| Terminal Sessions (Open/Close/GetAll) | §5, §12 | Opens a cash session per terminal per business date (IST); Close computes `Expected = Opening + CashIn − CashOut − Withdrawals`, requires a note if Counted differs from Expected. |
| `SaleItem` schema fix | (prerequisite) | Added nullable `ProductId` so a NoshDesk sale line has something to reference at all — previously only `ProductVariantId` (boutique-only, required) and `ProductionBatchId` (FreshlyMade-only) existed. Fixed the resulting ripple across five boutique-only handlers. |
| **NoshDesk POS sale** (`NoshDeskSale_Complete_Handler`) | §6-9 | The core operation. Validates stock across Terminal-allocated batches (physical) or Central batches (Central/Online) *before* any mutation — same fail-clean discipline as Day 2's Production Batch. Handles Gift/Sample (zero revenue, real `CostSnapshot` still recorded), Credit (creates a `CreditReceivable`, no payment required), feeds cash payments into the session's running `CashIn`, wrapped in an explicit DB transaction. |
| Credit collection | §9 | List, summary cards (Invoiced/Collected/Outstanding/Overdue/Due This Week), partial and full collection. Full write-off deferred per spec. |
| Operating Expenses | §10 | Terminal or Common scope, COGS/Opex classification. Terminal-scoped cash expenses reduce that session's `CashOut`. Raw-material purchases are explicitly *not* expenses (existing Day 2 rule, re-confirmed here). |
| NoshDesk Dashboard | §13 | Today/Yesterday/Week revenue, transactions today, Cash/E-Wallet/Bank split, alert chips (Out of Stock, Low Product Stock, Low Raw Materials, Overdue Credit, Open Sessions). Gross Profit Estimate computed *only* when the caller's role is Board/Owner/SuperAdmin — checked inside the handler, not just at the endpoint. |
| Daily Report | §14 | Revenue, transactions, average invoice, discounts, payment-method split, full sales log, same in-handler profit-visibility restriction as Dashboard. |
| Policy fix | (found during build) | `GET /api/inventory/central-products` loosened from Manager+ to any authenticated seller — Salesperson needs it to see stock when selling from a Central/Online channel, and it's read-only quantity data with no cost/margin exposure. |

### Frontend — 8 commits, ~17 files

| Area | What it covers |
|---|---|
| Sidebar rebrand | Dark near-black-green sidebar, regrouped into the exact nav structure from spec §1 (Dashboard / Point of Sale / Business Setup / Operations → Finance/Inventory/Production & Stock / Reports). |
| **NoshDesk POS page** | Channel selector, live product grid (stock source depends on channel type), order panel with qty/discount/Gift-Sample, Payment modal (Paid Now split across Cash/E-Wallet/Bank Transfer, or Credit with customer + days), receipt confirmation. Blocks selling at an unopened physical terminal with a direct link to open one. |
| Terminal Sessions page | Open/Close, Expected/Counted/Difference table, mandatory note on mismatch. |
| Expenses page | Terminal/Common scope, COGS/Opex. |
| Credit page | Summary cards, outstanding list, collection modal. |
| Dashboard page | KPI cards, clickable alert chips routing to the relevant screen, profit hidden with an explicit note (not just absent) for non-Owner roles. |
| Daily Report page | Stats, payment split, full sales log table. |
| Waste Log page | A filtered view of the existing Inventory Ledger (RawMaterialWaste + TerminalWaste rows) rather than a new data model — the ledger already has full traceability for these events. |

---

## Role enforcement — spec §3 ("do not rely only on hiding menu links")

Verified server-side, not just in the sidebar:

| Role | What's actually enforced |
|---|---|
| Board / Owner | Full access. `RequireOwner` policy = Board + Owner + SuperAdmin. |
| Manager | `OwnerOrManager` policy gates Terminal Sessions open/close, Purchases, Expenses, Credit, Production, Allocation, Dashboard, Daily Report. Product/Recipe edit (including selling price) was *already* `RequireOwner`-only since Day 1 — confirmed unchanged, so Manager genuinely cannot edit price or view the Recipe cost/margin screen. Profit figures on Dashboard/Daily Report are computed as `null` for Manager inside the handler itself — not filtered client-side, not just hidden by a missing card. |
| Salesperson | `RequireCashier` policy = Salesperson and above — POS sale and read-only stock/terminal lookups only. Cannot reach any `OwnerOrManager`-gated endpoint even by calling the API directly. |

---

## Worked example — the sale that ties Day 2 and Day 3 together

Using the Day 2 seeded Energy Bar batch (₹75.01/unit cost, per the Day 2 report) sold at
Weekend Bazaar:

```
2 Energy Bars — Cash, no discount:    2 × SellingPrice
1 Energy Bar  — E-Wallet:             1 × SellingPrice
1 Energy Bar  — Sample:               0 (price forced to 0, cost still = 75.01)

SubTotal        = 3 × SellingPrice           (Sample line contributes 0)
ItemDiscount    = 0
GrandTotal      = SubTotal + DeliveryCharge + ExtraCharge

Payments (Paid Now): Cash + E-Wallet must sum to exactly GrandTotal for the 3 paid units
  (the Sample takes no payment at all — it isn't part of "amount due")

Stock:  StockAllocationLine.QuantitySold      += 4  (all 4 units, incl. the Sample)
        StockAllocationLine.QuantityAtTerminal -= 4
Ledger: 4× MovementType.Sale rows, one per unit-consuming batch touched,
        each carrying ProductId + BatchId + TerminalId + ReferenceId=SaleId

TerminalSession.CashIn += (the Cash portion only, not E-Wallet)
```

This is the exact shape of Demo Script Step 4 (§16) — 2 Cash + 1 E-Wallet + 1 Sample —
and demonstrates the "Sample has zero revenue but reduces stock" acceptance criterion
directly in the math, not just as a claim.

---

## Demo Acceptance Table — self-assessment

| Area | Required proof | Status |
|---|---|---|
| Branding | Application is visibly NoshDesk | ✅ Sidebar rebrand, dark-green treatment |
| Navigation | Matches NoshDesk setup/operations mental model | ✅ Exact nav structure from spec §1 |
| Product | Energy Bar exists | ✅ (Day 1/2, unchanged) |
| Recipe | Ingredient + cost summary shown | ✅ (Day 1/2, unchanged) |
| Purchasing | Raw-material purchase exists | ✅ (Day 2, unchanged) |
| Production | Batch created | ✅ (Day 2, unchanged) |
| Central Stock | Production output visible | ✅ (Day 2, unchanged) |
| Allocation | Stock moved to Weekend Bazaar | ✅ (Day 2, unchanged) |
| POS | Terminal-specific sale works | ⚠️ Built and hand-verified; **not yet run against a live backend** |
| Payment | Cash + digital payment works | ⚠️ Same as above |
| Gift/Sample | Zero revenue + stock/cost movement | ⚠️ Same as above — verified in code and by the worked example, not yet clicked through |
| Credit | Outstanding credit is visible | ⚠️ Same as above |
| Expense | Terminal expense recorded | ⚠️ Same as above |
| Return/Waste | Allocation reconciles | ✅ (Day 2, unchanged — Day 3 didn't touch this path) |
| Cash Session | Open and close works | ⚠️ Built and hand-verified; not yet run live |
| Dashboard | Core KPIs / alerts | ⚠️ Same as above |
| Daily Report | Day results visible | ⚠️ Same as above |
| Security | Manager profit restriction demonstrated | ✅ Verified in the handler code (in-handler role check, not endpoint-only) — recommend confirming visually with a Manager login too |
| Ledger | Movements trace end-to-end | ✅ Sale movements write `ProductId`/`BatchId`/`TerminalId`/`ReferenceId` in the same shape Day 2's ledger fix already displays correctly |

**Every ⚠️ item is code-complete and was traced through by hand, but — consistent with
every prior day — has not been proven by clicking through a live running instance. That
loop (you run it, paste back whatever breaks) is what turned up every real bug so far,
and there's no reason to skip it now that the surface area is this much larger.**

---

## Known limitations

See `KNOWN_MVP_GAPS.md` for the full list with reasoning. Headline items:

- **PIN login (§3) was not built.** The spec's own "acceptable fallback" — keep secure
  BoutiquePOS authentication, which is what's already in place — was used instead, given
  the size of everything else in this phase. Documented as a deliberate choice, not an
  oversight.
- **Offline/PWA (§15) was not attempted.** Per the spec's own instruction — "a truthful
  MVP is better than an unreliable offline implementation" — this is documented as a
  Known MVP Gap rather than faked.
- A sale line that spans more than one batch (rare — only happens if a single product's
  stock at a terminal is split across two separate allocation events) records its
  `SaleItem.ProductionBatchId` as the *first* batch touched only, while the ledger still
  writes one accurate row per batch actually consumed. Full multi-batch line splitting
  was judged not worth the complexity for a 3-day MVP demo.
