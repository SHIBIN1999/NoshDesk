# NoshDesk Day 1 — Migration Notes

**This sandbox has no .NET SDK available** (no network access to the dotnet package
mirrors), so the actual EF Core migration (`Migrations/<timestamp>_NoshDeskMvpSchema.cs`
+ `.Designer.cs`, and the updated `BoutiqueDbContextModelSnapshot.cs`) could not be
generated or applied to a live Postgres instance from here.

## What to run locally

From `BoutiquePOS.Infrastructure/` (with the .NET 8 SDK and `dotnet-ef` installed):

```bash
dotnet ef migrations add NoshDeskMvpSchema \
    --startup-project ../BoutiquePOS.API \
    --context BoutiqueDbContext

dotnet ef database update \
    --startup-project ../BoutiquePOS.API \
    --context BoutiqueDbContext
```

This will diff the updated `BoutiqueDbContext.OnModelCreating` (already committed — see
all the new `ApplyConfiguration(...)` calls and the extended `Product`/`Tenant`/`User`/
`Sale`/`SaleItem`/`InventoryLedger` configuration blocks) against the last snapshot and
generate the correct `Up()`/`Down()` migration automatically. That is the
**authoritative** way to produce this migration — trust the EF tool output over the hand
-written SQL below if the two ever disagree.

## `NoshDeskMvpSchema.sql`

`NoshDeskMvpSchema.sql` in this folder is a **hand-written DDL sketch** of the schema
change, provided so the change can be reviewed without running the toolchain. It exists
for review purposes only — it is not wired into EF's migration history and should not be
run directly against a database that EF also manages, or the two will fall out of sync.
Once `dotnet ef migrations add` has been run for real, this file can be deleted.

## Validation gate impact

Because of this, two Day 1 validation gate items could not be verified from this
sandbox and must be checked locally:
- [ ] Backend builds with zero compilation errors — needs `dotnet build`.
- [ ] Database migration applies successfully to a clean database — needs `dotnet ef
      database update` against a real Postgres instance.

Everything else in the gate (schema/entities exist, seed data logic exists, roles exist,
docs exist) has been completed and is reviewable directly in the code.
