# NoshDesk Architecture (Day 1)

## Summary

NoshDesk Business Operations System (BOS) is built by **extending** the BoutiquePOS
Clean Architecture .NET 8 solution, not replacing it. Every architectural decision below
either explicitly retains a BoutiquePOS pattern or explains the minimum necessary change.

## Retained BoutiquePOS architecture

- **Clean Architecture layering**: `BoutiquePOS.Domain` (entities, enums, interfaces) →
  `BoutiquePOS.Application` (MediatR CQRS commands/queries/handlers/validators) →
  `BoutiquePOS.Infrastructure` (EF Core, Npgsql, JWT, password hashing, multi-tenancy) →
  `BoutiquePOS.API` (ASP.NET Core controllers, authorization policies). Unchanged.
- **MediatR CQRS pattern**: every new NoshDesk capability (RawMaterials, Terminals,
  Users/Team, Recipes) follows the existing `Feature_Action_Command|Query`,
  `Feature_Action_Response`, `Feature_Action_Validator`, `Feature_Action_Handler` naming
  and file convention used throughout Categories/Products/Suppliers/PurchaseOrders/etc.
- **EF Core + PostgreSQL**: `BoutiqueDbContext` remains the single `DbContext`. New
  entities are added as new `DbSet<T>` properties with `IEntityTypeConfiguration<T>`
  classes under `Persistence/Configurations/<Area>/`, mirroring the existing
  `Configurations/Billing`, `Configurations/Purchasing`, etc. folders.
  `docs/migrations/` documents how the actual migration is generated (this sandbox had no
  .NET SDK — see that folder's README).
- **Tenant-aware data ownership**: every new entity extends `TenantAwareEntity` (adds
  `TenantId`, inherited from `BaseEntity`'s `Id`/`CreatedAt`/`UpdatedAt`), exactly like
  every existing BoutiquePOS entity. `ITenantContext`/`TenantResolverMiddleware` are
  untouched — tenant resolution still comes from the `X-Tenant-Slug` header.
- **JWT / server-side authorization**: `IJwtService`, `JwtService`, the
  `AddAuthentication().AddJwtBearer(...)` block, and the claims shape (`NameIdentifier`,
  `Email`, `Role`, `tenantId`) are all unchanged. Only the **role name strings** carried
  in the `Role` claim changed (see Entity Mapping doc) — `PolicyNames`/`Program.cs`
  policy definitions were updated to require the new names, in the same shape as before
  (`RequireSuperAdmin` / `RequireOwner` / `RequireManager` / `RequireCashier` /
  `OwnerOrManager`, plus a new `RequireBoard`).
- **Product / Category / Customer / Supplier / Purchase / GoodsReceipt / Inventory
  Ledger / Sale / SaleItem / Payment / split-payment / audit trail patterns**: all
  reused. NoshDesk-specific fields were **added** to `Product`, `Tenant`, `User`,
  `InventoryLedger`, `Sale`, `SaleItem` rather than replacing those entities — see
  `NOSHDESK_ENTITY_MAPPING.md` for the field-by-field breakdown.
- **React/Vite frontend structure, service layer, protected routes**: `Sidebar` /
  `AppRoutes` / `Layout` / `ProtectedRoute` / the `services/<area>/*Service.ts` +
  `types/*.ts` + `pages/<area>/*Page.tsx` convention are all retained; NoshDesk screens
  are added following the exact same three-file (types → service → page) pattern used by
  `catalog/categoryService.ts` etc.

## Added NoshDesk modules

New bounded areas, each following the existing Domain/Application/Infrastructure/API
layering:

| Area | Domain namespace | Purpose |
|---|---|---|
| Production | `BoutiquePOS.Domain.Entities.Production` | RawMaterial, Recipe, RecipeItem, PurchaseLot, PurchaseLotItem, ProductionBatch, StockAllocation, StockAllocationLine — the food-production chain (Purchase → Recipe → Batch → Central Stock → Allocation). |
| Terminals | `BoutiquePOS.Domain.Entities.Terminals` | Terminal (Central Warehouse + selling channels: Online/PopUp/OwnStore/Partner/Aggregator). |
| Finance | `BoutiquePOS.Domain.Entities.Finance` | TerminalSession (cash sessions), Expense, CreditReceivable — Day 1 schema only; workflows land Day 2/3. |

## Dependency flow

Unchanged from BoutiquePOS: `API → Application → Domain`, `Infrastructure → Domain` (and
`Infrastructure` is wired into `API` only via `DependencyInjection.AddInfrastructure()`
in `Program.cs`). The new Production/Terminals/Finance namespaces sit in `Domain` and
`Infrastructure` exactly like the existing Billing/Purchasing/Supplier namespaces — no
new project references were needed, and no layer now depends on a layer it didn't
already depend on.

## Transaction boundaries

Each MediatR handler remains the unit of work: one handler = one `SaveChangesAsync` call
(occasionally two around read-then-write validation, matching existing handlers like
`GoodsReceipt_Create_Handler`). `Recipe_Upsert_Handler` is the one new handler that
touches multiple entities (Recipe header + N RecipeItems) in a single `SaveChangesAsync`,
consistent with how `Product_Create_Handler`/`CompleteSale_Handler` already batch
related inserts into one transaction via EF Core's change tracker.

## Tenant-isolation approach

Unchanged. Every query in every new handler filters by `_tenantContext.TenantId` exactly
like existing handlers (see any `RawMaterial_GetAll_Handler`/`Terminal_GetAll_Handler` —
`Where(x => x.TenantId == tenantId)` is always the first clause). No new entity is
queried or written without this filter. `TenantAwareEntity` inheritance plus this handler
convention is the same two-layer isolation strategy BoutiquePOS already used; NoshDesk
does not introduce a different mechanism.
