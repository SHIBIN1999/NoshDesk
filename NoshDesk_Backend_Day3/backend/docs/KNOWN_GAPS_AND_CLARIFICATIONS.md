# NoshDesk — Known Gaps & Clarifications (Day 1)

Per the Day 1 spec: *"If the RFP and Board Training appear to differ, do not silently
choose one — record the item here."* Since only the Feature Catalogue (xlsx) and Board
Training were fully available in this environment (RFP PDF was not among the source
documents provided for this specific build), items below also capture places where the
Feature Catalogue and the Day 1 build spec required a judgment call, and every place the
Day 1 implementation deliberately deferred something to Day 2/3.

## 1. Environment limitation (build/migration verification)

This build was produced in a sandbox with **no .NET SDK available** and no live
PostgreSQL instance. All C# was hand-written against the actual BoutiquePOS source (not
guessed), and cross-checked file-by-file for namespace/type correctness, but it has **not
been run through `dotnet build` or `dotnet ef database update`**. See
`docs/migrations/README.md` for exact commands to finish this locally. Treat the two
build/migration checkboxes in the Day 1 Validation Gate as **unverified** until run.

## 2. Role hierarchy — enum ordinal risk on existing data

`UserRole` was converted in place (`BoutiqueOwner→Owner`, `StoreManager→Manager`,
`Cashier→Salesperson`, plus a new `Board` inserted *above* `Owner`). If `Role` is
persisted as its integer ordinal (EF Core's default when no `HasConversion<string>()` is
applied — which is the case in the inherited `BoutiqueDbContext` `User` configuration),
inserting `Board` above `Owner` **shifts every ordinal below it**. This is harmless for
the freshly seeded NuttyNosh Demo tenant (seeded after the enum change) but would corrupt
role data on any database that already had BoutiquePOS retail users in it. A one-time
`UPDATE "Users" SET "Role" = ...` remap (or switching the column to
`HasConversion<string>()`, which is the more robust long-term fix) is required before
this migration touches a database with pre-existing users. Not applicable to a clean/demo
deployment.

## 3. `InventoryLedger` quantity columns stay `int`, not `decimal`

NoshDesk sells by weight/volume (Gram/Ml selling units), which is fractional. The
"correct" long-term type for `InventoryLedger.QuantityBefore/Change/After` is `decimal`.
On Day 1 these were deliberately **left as `int`** (unchanged from BoutiquePOS) because
six existing handlers/DTOs (`GetInventoryLedger_Response`, `GetStockMovementSummary`,
`AdjustStock`, `CompleteSale`, `ProcessReturn`, `ProcessExchange`) read them as `int` and
widening the type would have forced changes across all of them — more surface area than
Day 1's "don't rewrite working code" mandate should risk. **This must be revisited before
Day 2 production/allocation ledger movements go live**, since a 2.5 kg batch yield cannot
be represented as an `int`. Tracked here rather than silently worked around.

## 4. Recipe costing engine is a stub, not the real engine

`Recipe_Upsert_Handler` computes `CalculatedBatchCost`/`CalculatedUnitCost`/
`GrossMarginPercent` using the *most recent* `PurchaseLotItem.LandedUnitCost` per raw
material, with no proration, no weighted-average-cost logic, and no historical-cost
snapshotting rules applied. This satisfies "a basic Recipe tab must be visible, even if
Day 2 completes calculations" (explicit Day 1 spec language) but the numbers it shows
should be treated as illustrative only until the Day 2 costing engine replaces this
handler's math.

## 5. Purchase Lot tax/delivery proration not implemended

`PurchaseLotItem.AllocatedTax` / `AllocatedDelivery` / `LandedUnitCost` fields exist in
the schema (per spec) but there is no Day 1 handler that actually prorates a
`PurchaseLot`'s header-level `TaxAmount`/`DeliveryCharge` across its lines yet — no
"Record Purchase" create/list screen was built in the time available (see item 8 below).
`LandedUnitCost` will read as 0 or equal to `BaseUnitCost` for any data entered before
that handler exists.

## 6. Stock-allocation invariant is documented, not DB-enforced

The core rule *"Allocated = Sold + Returned + Wasted + At Terminal"* (Key Business Rule,
Feature Catalogue) is captured as a doc comment on `StockAllocationLine` and will be an
application-layer responsibility once the allocate/return/waste handlers are built
(Day 2/3). No Postgres trigger or CHECK constraint enforces it yet.

## 7. Role/permission matrix is not yet enforced per-module

The Feature Catalogue's Role & Access Matrix (Board/Owner/Manager/Salesperson vs. each
module) is richer than the four ASP.NET policies inherited from BoutiquePOS
(`RequireBoard`/`RequireOwner`/`RequireManager`/`RequireCashier`, plus `OwnerOrManager`).
For example, "Reports – profit & margins" should be hidden from Manager/Salesperson, and
"Team management" should let Manager view but not create. Day 1 wires the *existing*
four-tier policy shape onto the new role names; the finer per-module matrix (and a
data-driven permission engine, which the spec explicitly says not to build on Day 1) is a
Day 2/3 item.

## 8. Screens not built on Day 1 (explicitly out of scope, listed for traceability)

Per the Day 1 spec's "Explicitly NOT Required" list, plus a few Day 1-adjacent screens
that the schema supports but that didn't make the Day 1 UI cut: Record Purchase
(create/list `PurchaseLot`), Production Batch entry, Stock Allocation, Terminal Session
open/close, Expense entry, Credit Receivable collection. All backing entities/EF
configs exist; only the UI + a handful of Create/Update handlers remain.

## 9. SuperAdmin not seeded per-tenant

`SuperAdmin` is a platform-level role (per both the Day 1 spec and the Feature Catalogue,
which calls out "Platform Admin – separate platform role"). The NuttyNosh Demo seed
intentionally creates one user per **tenant** role (Board/Owner/Manager/Salesperson) and
does not create a SuperAdmin — platform-admin provisioning is out of scope for a
tenant-seeding routine and belongs in a separate platform bootstrap, not covered by
Day 1.

---

# Day 2 Addendum

## 10. Day 2 demo data is seeded via plain EF Core, not the MediatR handlers

`SeedDay2DemoDataAsync` (in `NoshDeskSeedData.cs`) replicates the exact math of
`PurchaseLot_Create_Handler` / `ProductionBatch_Create_Handler` /
`StockAllocation_Allocate_Handler`, but does so as direct EF Core entity construction
rather than calling those handlers through `IMediator`. Reason: `ICurrentUserContext` and
`ITenantContext` are both resolved from the current HTTP request (JWT claims and
tenant-resolution middleware respectively) — neither exists at application-startup
seeding time, so `ICurrentUserContext.UserId` would throw immediately if a handler tried
to use it during seeding. Faking a request context just for seeding was judged riskier
(touching the auth/tenant pipeline) than accepting the small duplication of formula logic
between the seeder and the handlers. If the two ever drift apart, the seeder is the one
that's stale — the handlers are the source of truth.

## 11. Landed-cost and recipe-cost proration are both "by line value", explicitly

Per Day 2 spec §2 ("Proration may be by line value for the MVP, provided it is
deterministic and documented"): every tax/delivery proration in
`PurchaseLot_Create_Handler` divides each line's share of tax/delivery by
`LineAmount / Subtotal`. There is no proration by weight, volume, or unit count — a
2000g line and a 5000g line are prorated purely by their money value, not their
quantity. This is documented here and in the handler's own comments so a future reader
doesn't assume a different (e.g. by-weight) proration rule was intended.

## 12. Recipe/Batch cost formula: Overhead/Sales/Marketing % apply to the SAME base

Per Day 2 spec §5, Overhead %, Sales Expense %, and Marketing Expense % are each applied
as a percentage of the *same* direct-cost subtotal (Ingredient + Packaging + Labour +
Electricity) — they are not compounded on top of each other, and they are not applied to
different bases. `Batch Cost = DirectCost + DirectCost×Overhead% + DirectCost×SalesExpense%
+ DirectCost×MarketingExpense%`. This is the one place the spec's plain-language ASCII
formula was genuinely ambiguous (it lists them as additive line items but doesn't state
the percentage base for each), so the choice is recorded here rather than left implicit.

## 13. Production Batch consumption is FEFO, matching Raw Material Waste

Both `ProductionBatch_Create_Handler` and `RawMaterial_Waste_Handler` consume raw
material from `PurchaseLotItem` rows in the same deterministic order: soonest-expiring
lot first (nulls — no expiry set — treated as expiring last), tie-broken by which lot was
purchased first. This is FEFO (first-expiry-first-out), the standard discipline for a
food business, and is applied consistently rather than each handler picking its own
order.

## 14. Allocation invariant is guarded in the Return/Waste handlers, not DB-enforced

Per Day 2 spec §10, `StockAllocation_Return_Handler` and `StockAllocation_Waste_Handler`
explicitly recompute `Sold + Returned + Wasted + AtTerminal` after every mutation and
return a validation-error `Result.Failure` (not an exception) if it doesn't equal
`Allocated`. Given the arithmetic in both handlers is a straightforward add/subtract pair
on the same line, this check should never actually fire — it exists as a safety net and a
literal implementation of the spec's "if a discrepancy exists, show it as a validation
error" requirement, not because a discrepancy is expected to occur in normal operation.
There is still no database-level CHECK constraint or trigger enforcing this (see Day 1
gap item 6) — it remains an application-layer guarantee only.

## 15. Sold quantity is not yet decremented by any Day 2 handler

`StockAllocationLine.QuantitySold` exists in the Day 1 schema and is read by the
reconciliation check, but no Day 2 handler writes to it — POS sales don't yet decrement
terminal-allocated stock (that wiring belongs to Day 3, when POS billing is connected to
NoshDesk stock instead of boutique `ProductVariant` stock). Every seeded/created
allocation line therefore has `QuantitySold = 0` until Day 3.

## 16. Environment: this Day 2 build was also unverified against a live backend

Same limitation as Day 1: this sandbox has no .NET SDK, so the C# above was hand-reviewed
(namespace/DbSet-name audit, brace/paren balance, and a systematic check that the two
namespace-collision bugs found during Day 1's real-build feedback don't recur anywhere in
the new code) but not compiled. The **frontend** for Day 2, by contrast, **was** verified
with a real `npx tsc -b` and `npm run build` in this sandbox (npm is available here; the
.NET SDK download domains are not) — see `DAY2_IMPLEMENTATION_REPORT.md`.
