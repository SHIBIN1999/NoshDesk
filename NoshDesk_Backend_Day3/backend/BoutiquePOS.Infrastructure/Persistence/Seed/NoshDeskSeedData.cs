using BoutiquePOS.Domain.Entities;
using BoutiquePOS.Domain.Entities.Catalog;
using BoutiquePOS.Domain.Entities.Production;
using BoutiquePOS.Domain.Entities.Supplier;
using BoutiquePOS.Domain.Entities.Terminals;
using BoutiquePOS.Domain.Entities.Inventory;
using BoutiquePOS.Domain.Enums;
using BoutiquePOS.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BoutiquePOS.Infrastructure.Persistence.Seed;

/// <summary>
/// NoshDesk Day 1 — seeds the "NuttyNosh Demo" demonstration tenant per the Day 1 spec
/// (section 8: Create Migration + Seed Data). This is NOT convenience data — the Day 2
/// and Day 3 demos are written assuming this exact tenant/data exists.
///
/// Idempotent: safe to call on every startup. Runs only if the "nutty-nosh-demo" tenant
/// does not already exist, so re-running the app never duplicates seed data.
/// </summary>
public static class NoshDeskSeedData
{
    public const string DemoTenantSlug = "nutty-nosh-demo";

    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<BoutiqueDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>()
            .CreateLogger("NoshDeskSeedData");

        var tenantExists = await context.Tenants.AnyAsync(t => t.Slug == DemoTenantSlug);
        if (tenantExists)
        {
            // NoshDesk Day 2 fix: the original Day 1 guard returned here unconditionally,
            // which meant the Day 2 demo chain below could NEVER run once the Day 1
            // tenant already existed (true for every subsequent app startup after the
            // first). Load what Day 2 needs from the DB instead of skipping outright.
            logger.LogInformation(
                "NoshDesk demo tenant '{Slug}' already exists — skipping Day 1 master-data seed, checking Day 2 demo chain.",
                DemoTenantSlug);

            var existingTenant = await context.Tenants.SingleAsync(t => t.Slug == DemoTenantSlug);
            var existingOwner = await context.Users.SingleAsync(u => u.TenantId == existingTenant.Id && u.Role == UserRole.Owner);
            var existingAlmonds = await context.RawMaterials.SingleAsync(r => r.TenantId == existingTenant.Id && r.Name == "Almonds");
            var existingCashews = await context.RawMaterials.SingleAsync(r => r.TenantId == existingTenant.Id && r.Name == "Cashews");
            var existingDates = await context.RawMaterials.SingleAsync(r => r.TenantId == existingTenant.Id && r.Name == "Dates");
            var existingPumpkinSeeds = await context.RawMaterials.SingleAsync(r => r.TenantId == existingTenant.Id && r.Name == "Pumpkin Seeds");
            var existingWrapper = await context.RawMaterials.SingleAsync(r => r.TenantId == existingTenant.Id && r.Name == "Wrapper / Packaging");
            var existingEnergyBar = await context.Products.SingleAsync(p => p.TenantId == existingTenant.Id && p.Name == "Energy Bar");
            var existingRecipe = await context.Recipes.Include(r => r.Items)
                .SingleAsync(r => r.TenantId == existingTenant.Id && r.ProductId == existingEnergyBar.Id && r.IsActiveVersion);
            var existingBazaar = await context.Terminals.SingleAsync(t => t.TenantId == existingTenant.Id && t.Name == "Weekend Bazaar");

            // Recipe seeded before this fix used StandardYield=20 without Pumpkin Seeds;
            // bring it in line with the Day 2 spec figure (28, incl. Pumpkin Seeds) so the
            // demo chain below produces the exact spec'd numbers even on an existing tenant.
            if (existingRecipe.StandardYield != 28 || !existingRecipe.Items.Any(i => i.RawMaterialId == existingPumpkinSeeds.Id))
            {
                existingRecipe.StandardYield = 28;
                if (!existingRecipe.Items.Any(i => i.RawMaterialId == existingPumpkinSeeds.Id))
                {
                    context.RecipeItems.Add(new RecipeItem
                    {
                        TenantId = existingTenant.Id, RecipeId = existingRecipe.Id,
                        RawMaterialId = existingPumpkinSeeds.Id, QuantityRequired = 200, Unit = "g"
                    });
                }
                var wrapperItem = existingRecipe.Items.FirstOrDefault(i => i.RawMaterialId == existingWrapper.Id);
                if (wrapperItem is not null) wrapperItem.QuantityRequired = 28;
                await context.SaveChangesAsync();
                logger.LogInformation("Updated existing Energy Bar recipe to match Day 2 spec figures (yield 28, incl. Pumpkin Seeds).");
            }

            await SeedDay2DemoDataAsync(context, logger, existingTenant.Id, existingOwner.Id,
                existingAlmonds, existingCashews, existingDates, existingPumpkinSeeds, existingWrapper,
                existingEnergyBar, existingRecipe, existingBazaar.Id);
            return;
        }

        logger.LogInformation("Seeding NoshDesk demo tenant '{Slug}' (NuttyNosh Demo)...", DemoTenantSlug);

        // ── Business / Tenant ────────────────────────────────────────────
        var tenant = new Tenant
        {
            Name = "NuttyNosh Demo",
            Slug = DemoTenantSlug,
            IsActive = true,
            Currency = "INR",
            ReceiptFooterText = "Thank you for shopping with NuttyNosh!"
        };
        context.Tenants.Add(tenant);

        // ── Users — one per NoshDesk role ────────────────────────────────
        // Demo password for every seeded user: "NoshDesk@123" (change immediately in any
        // non-demo environment). SuperAdmin is a platform role and is intentionally NOT
        // seeded per-tenant here — see docs/KNOWN_GAPS_AND_CLARIFICATIONS.md.
        const string demoPassword = "NoshDesk@123";

        var board = new User
        {
            TenantId = tenant.Id,
            FullName = "Asha Board",
            Email = "board@nuttynosh.demo",
            PasswordHash = passwordHasher.Hash(demoPassword),
            Role = UserRole.Board,
            IsActive = true
        };
        var owner = new User
        {
            TenantId = tenant.Id,
            FullName = "Rohan Owner",
            Email = "owner@nuttynosh.demo",
            PasswordHash = passwordHasher.Hash(demoPassword),
            Role = UserRole.Owner,
            IsActive = true
        };
        var manager = new User
        {
            TenantId = tenant.Id,
            FullName = "Priya Manager",
            Email = "manager@nuttynosh.demo",
            PasswordHash = passwordHasher.Hash(demoPassword),
            Role = UserRole.Manager,
            IsActive = true
        };
        var salesperson = new User
        {
            TenantId = tenant.Id,
            FullName = "Kiran Salesperson",
            Email = "sales@nuttynosh.demo",
            PasswordHash = passwordHasher.Hash(demoPassword),
            Role = UserRole.Salesperson,
            IsActive = true
        };
        context.Users.AddRange(board, owner, manager, salesperson);

        // ── Terminals — Central Warehouse + selling channels ─────────────
        var central = new Terminal
        {
            TenantId = tenant.Id,
            Name = "Central Warehouse / Online",
            Type = TerminalType.CentralWarehouse,
            Location = "Central Warehouse",
            IsActive = true
        };
        var bazaar = new Terminal
        {
            TenantId = tenant.Id,
            Name = "Weekend Bazaar",
            Type = TerminalType.PopUp,
            Location = "Community Grounds",
            IsActive = true
        };
        var ownStore = new Terminal
        {
            TenantId = tenant.Id,
            Name = "Own Store",
            Type = TerminalType.OwnStore,
            Location = "NuttyNosh Retail Counter",
            IsActive = true
        };
        context.Terminals.AddRange(central, bazaar, ownStore);

        manager.PrimaryTerminalId = ownStore.Id;
        salesperson.PrimaryTerminalId = ownStore.Id;

        // ── Category ──────────────────────────────────────────────────────
        var category = new Category
        {
            TenantId = tenant.Id,
            Name = "Healthy Snacks",
            Description = "Freshly made energy snacks and trail mixes",
            IsActive = true
        };
        context.Categories.Add(category);

        // ── Supplier (needed for PurchaseLot vendor FK) ──────────────────
        var supplier = new BoutiquePOS.Domain.Entities.Supplier.Supplier
        {
            TenantId = tenant.Id,
            SupplierCode = "SUP-001",
            Name = "Wholesome Nuts & Co.",
            IsActive = true,
            IsPreferred = true,
            SupplierType = SupplierType.General
        };
        context.Suppliers.Add(supplier);
        var supplierContact = new SupplierContact
        {
            SupplierId = supplier.Id,
            ContactPersonName = "Wholesome Nuts & Co. Sales Desk",
            Phone = "9999900000",
            Email = "sales@wholesomenuts.demo"
        };
        context.SupplierContacts.Add(supplierContact);

        // ── Raw Materials ─────────────────────────────────────────────────
        var almonds = new RawMaterial { TenantId = tenant.Id, Name = "Almonds", Category = "Nuts", Unit = "g", ReorderLevel = 2000, IsActive = true };
        var cashews = new RawMaterial { TenantId = tenant.Id, Name = "Cashews", Category = "Nuts", Unit = "g", ReorderLevel = 2000, IsActive = true };
        var dates = new RawMaterial { TenantId = tenant.Id, Name = "Dates", Category = "Dried Fruit", Unit = "g", ReorderLevel = 1500, IsActive = true };
        var pumpkinSeeds = new RawMaterial { TenantId = tenant.Id, Name = "Pumpkin Seeds", Category = "Seeds", Unit = "g", ReorderLevel = 1000, IsActive = true };
        var wrapper = new RawMaterial { TenantId = tenant.Id, Name = "Wrapper / Packaging", Category = "Packaging", Unit = "pcs", ReorderLevel = 200, IsActive = true };
        context.RawMaterials.AddRange(almonds, cashews, dates, pumpkinSeeds, wrapper);

        // ── Products ──────────────────────────────────────────────────────
        var energyBar = new Product
        {
            TenantId = tenant.Id,
            Name = "Energy Bar",
            ProductCode = "NOSH-EB-001",
            CategoryId = category.Id,
            Description = "Dense nut-and-date energy bar",
            GstRate = 5m,
            IsActive = true,
            ProductType = ProductType.FreshlyMade,
            SellingUnit = SellingUnit.Piece,
            SellingPrice = 60m,
            LowStockThreshold = 20,
            HasExpiry = true,
            DefaultShelfLifeDays = 21
        };
        var energyBites = new Product
        {
            TenantId = tenant.Id,
            Name = "Energy Bites / Pods",
            ProductCode = "NOSH-EBP-001",
            CategoryId = category.Id,
            Description = "Bite-sized rolled energy pods",
            GstRate = 5m,
            IsActive = true,
            ProductType = ProductType.FreshlyMade,
            SellingUnit = SellingUnit.Piece,
            SellingPrice = 15m,
            LowStockThreshold = 50,
            HasExpiry = true,
            DefaultShelfLifeDays = 14
        };
        var trailMix = new Product
        {
            TenantId = tenant.Id,
            Name = "Trail Mix",
            ProductCode = "NOSH-TM-001",
            CategoryId = category.Id,
            Description = "Roasted nut, seed and dried-fruit mix",
            GstRate = 5m,
            IsActive = true,
            ProductType = ProductType.FreshlyMade,
            SellingUnit = SellingUnit.Gram,
            SellingPrice = 4m, // per gram
            LowStockThreshold = 5000,
            HasExpiry = true,
            DefaultShelfLifeDays = 45
        };
        context.Products.AddRange(energyBar, energyBites, trailMix);

        // ── Recipe (Day 2 demonstration dataset — spec §12) for Energy Bar ──────────
        var energyBarRecipe = new Recipe
        {
            TenantId = tenant.Id,
            ProductId = energyBar.Id,
            Version = 1,
            IsActiveVersion = true,
            StandardYield = 28, // pieces per batch — Day 2 spec §12 demo figure
            PackagingCost = 40m,
            LabourHours = 2m,
            LabourRate = 150m,
            ElectricityHours = 1m,
            ElectricityRate = 12m,
            OverheadPercent = 10m,
            SalesExpensePercent = 5m,
            MarketingExpensePercent = 5m,
            MakingProcess = "Soak dates, blend with roasted nuts and seeds, press into tray, cut and wrap.",
            Notes = "Seed recipe — CalculatedUnitCost is recomputed from live purchase-lot landed costs whenever the recipe is saved (see Recipe_Upsert_Handler)."
        };
        context.Recipes.Add(energyBarRecipe);
        context.RecipeItems.AddRange(
            new RecipeItem { TenantId = tenant.Id, RecipeId = energyBarRecipe.Id, RawMaterialId = almonds.Id, QuantityRequired = 400, Unit = "g" },
            new RecipeItem { TenantId = tenant.Id, RecipeId = energyBarRecipe.Id, RawMaterialId = cashews.Id, QuantityRequired = 300, Unit = "g" },
            new RecipeItem { TenantId = tenant.Id, RecipeId = energyBarRecipe.Id, RawMaterialId = dates.Id, QuantityRequired = 600, Unit = "g" },
            new RecipeItem { TenantId = tenant.Id, RecipeId = energyBarRecipe.Id, RawMaterialId = pumpkinSeeds.Id, QuantityRequired = 200, Unit = "g" },
            new RecipeItem { TenantId = tenant.Id, RecipeId = energyBarRecipe.Id, RawMaterialId = wrapper.Id, QuantityRequired = 28, Unit = "pcs" }
        );

        await context.SaveChangesAsync();

        logger.LogInformation(
            "NoshDesk demo tenant seeded: Tenant={TenantId}, Users=4, Terminals=3, RawMaterials=5, Products=3, Recipes=1.",
            tenant.Id);

        await SeedDay2DemoDataAsync(context, logger, tenant.Id, owner.Id,
            almonds, cashews, dates, pumpkinSeeds, wrapper, energyBar, energyBarRecipe, bazaar.Id);
    }

    /// <summary>
    /// NoshDesk Day 2 — the full demonstration chain from spec §12/§13:
    /// Record Purchase (Nut Supply Co, with tax + delivery so landed cost is visibly
    /// non-trivial) -> Production Batch (28 Energy Bars, consuming the just-purchased
    /// materials) -> Allocation (10 units to Weekend Bazaar).
    ///
    /// This is deliberately plain EF Core, NOT a call through the MediatR handlers
    /// (PurchaseLot_Create_Handler / ProductionBatch_Create_Handler / StockAllocation_
    /// Allocate_Handler) even though it mirrors their exact math: those handlers depend on
    /// ICurrentUserContext/ITenantContext, which are resolved from the current HTTP
    /// request's JWT claims and tenant-resolution middleware — neither exists yet at
    /// app-startup seeding time. Duplicating the calculation here (rather than trying to
    /// fake a request context) keeps the dependency direction simple and avoids adding a
    /// startup-only code path into the auth/tenant-resolution pipeline. See
    /// docs/KNOWN_GAPS_AND_CLARIFICATIONS.md for the Day 2 addendum on this.
    ///
    /// Idempotent: skipped if a PurchaseLot already exists for this tenant.
    /// </summary>
    private static async Task SeedDay2DemoDataAsync(
        BoutiqueDbContext context, ILogger logger, Guid tenantId, Guid ownerUserId,
        RawMaterial almonds, RawMaterial cashews, RawMaterial dates, RawMaterial pumpkinSeeds, RawMaterial wrapper,
        Product energyBar, Recipe energyBarRecipe, Guid bazaarTerminalId)
    {
        var alreadySeeded = await context.PurchaseLots.AnyAsync(p => p.TenantId == tenantId);
        if (alreadySeeded)
        {
            logger.LogInformation("Day 2 demo data already exists for this tenant — skipping.");
            return;
        }

        logger.LogInformation("Seeding Day 2 demo chain: purchase -> production batch -> allocation...");

        // ── 1. Record Purchase — "Nut Supply Co." (spec §12) ────────────────────────
        var nutSupplyCo = new BoutiquePOS.Domain.Entities.Supplier.Supplier
        {
            TenantId = tenantId,
            SupplierCode = "SUP-002",
            Name = "Nut Supply Co.",
            IsActive = true,
            IsPreferred = true,
            SupplierType = SupplierType.General
        };
        context.Suppliers.Add(nutSupplyCo);
        context.SupplierContacts.Add(new SupplierContact
        {
            SupplierId = nutSupplyCo.Id,
            ContactPersonName = "Nut Supply Co. Sales Desk",
            Phone = "9999911111",
            Email = "sales@nutsupplyco.demo"
        });

        // Realistic per-gram prices (INR). Quantities exactly as spec'd in §12.
        var purchaseLines = new[]
        {
            (Material: almonds, Quantity: 5000m, RatePerGram: 1.20m),
            (Material: cashews, Quantity: 3000m, RatePerGram: 1.60m),
            (Material: dates, Quantity: 4000m, RatePerGram: 0.35m),
            (Material: pumpkinSeeds, Quantity: 2000m, RatePerGram: 0.90m),
        };

        var subtotal = purchaseLines.Sum(l => l.Quantity * l.RatePerGram);
        const decimal taxAmount = 350m;
        const decimal deliveryCharge = 150m;

        var purchaseLot = new PurchaseLot
        {
            TenantId = tenantId,
            SupplierId = nutSupplyCo.Id,
            PurchaseDate = DateTime.UtcNow,
            InvoiceNumber = "NSC-DEMO-0001",
            TaxAmount = taxAmount,
            DeliveryCharge = deliveryCharge,
            PaidBy = "Owner - Bank",
            TotalAmount = subtotal + taxAmount + deliveryCharge,
            CreatedByUserId = ownerUserId
        };
        context.PurchaseLots.Add(purchaseLot);

        var purchaseLedger = new List<InventoryLedger>();
        var lotItemsByMaterial = new Dictionary<Guid, PurchaseLotItem>();

        foreach (var line in purchaseLines)
        {
            var lineAmount = line.Quantity * line.RatePerGram;
            // Same deterministic by-line-value proration as PurchaseLot_Create_Handler.
            var lineShare = lineAmount / subtotal;
            var allocatedTax = Math.Round(taxAmount * lineShare, 2);
            var allocatedDelivery = Math.Round(deliveryCharge * lineShare, 2);
            var landedLineCost = lineAmount + allocatedTax + allocatedDelivery;
            var landedUnitCost = Math.Round(landedLineCost / line.Quantity, 4);

            var lotItem = new PurchaseLotItem
            {
                TenantId = tenantId,
                PurchaseLot = purchaseLot,
                RawMaterialId = line.Material.Id,
                Quantity = line.Quantity,
                Unit = "g",
                LineAmount = lineAmount,
                BaseUnitCost = Math.Round(lineAmount / line.Quantity, 4),
                AllocatedTax = allocatedTax,
                AllocatedDelivery = allocatedDelivery,
                LandedUnitCost = landedUnitCost,
                QuantityRemaining = line.Quantity
            };
            context.PurchaseLotItems.Add(lotItem);
            lotItemsByMaterial[line.Material.Id] = lotItem;

            purchaseLedger.Add(new InventoryLedger
            {
                TenantId = tenantId,
                RawMaterialId = line.Material.Id,
                PurchaseLotId = purchaseLot.Id,
                MovementType = MovementType.PurchaseReceipt,
                ReferenceId = purchaseLot.Id,
                ReferenceType = nameof(PurchaseLot),
                QuantityBefore = 0,
                QuantityChange = (int)line.Quantity,
                QuantityAfter = (int)line.Quantity,
                Reason = $"Purchase from {nutSupplyCo.Name} (Inv# {purchaseLot.InvoiceNumber})",
                CreatedByUserId = ownerUserId,
                OccurredAt = DateTime.UtcNow
            });
        }
        context.InventoryLedger.AddRange(purchaseLedger);
        await context.SaveChangesAsync();
        logger.LogInformation("Day 2 demo: purchase recorded — subtotal={Subtotal}, tax={Tax}, delivery={Delivery}, total={Total}.",
            subtotal, taxAmount, deliveryCharge, purchaseLot.TotalAmount);

        // ── 2. Production Batch — 28 Energy Bars, consuming the lot just purchased ──
        var scaleRatio = 28m / energyBarRecipe.StandardYield; // = 1 for this demo batch
        var requiredByMaterial = new Dictionary<Guid, decimal>
        {
            [almonds.Id] = 400m * scaleRatio,
            [cashews.Id] = 300m * scaleRatio,
            [dates.Id] = 600m * scaleRatio,
            [pumpkinSeeds.Id] = 200m * scaleRatio,
        };

        var batchCode = $"EB-{DateTime.UtcNow:yyyyMMdd}-01";
        var batch = new ProductionBatch
        {
            TenantId = tenantId,
            ProductId = energyBar.Id,
            BatchCode = batchCode,
            RecipeId = energyBarRecipe.Id,
            ActualYield = 28,
            ManufactureDate = DateTime.UtcNow,
            ExpiryDate = energyBar.HasExpiry && energyBar.DefaultShelfLifeDays.HasValue
                ? DateTime.UtcNow.AddDays(energyBar.DefaultShelfLifeDays.Value) : null,
            ProducedByUserId = ownerUserId,
            Notes = "Day 2 demo batch — seeded automatically.",
            QuantityAvailable = 28,
            Status = ProductionBatchStatus.Available
        };
        context.ProductionBatches.Add(batch);

        var productionLedger = new List<InventoryLedger>();
        decimal rawMaterialActualCost = 0m;

        foreach (var (materialId, required) in requiredByMaterial)
        {
            var lotItem = lotItemsByMaterial[materialId];
            var before = lotItem.QuantityRemaining;
            lotItem.QuantityRemaining -= required;
            rawMaterialActualCost += required * lotItem.LandedUnitCost;

            productionLedger.Add(new InventoryLedger
            {
                TenantId = tenantId,
                RawMaterialId = materialId,
                PurchaseLotId = purchaseLot.Id,
                BatchId = batch.Id,
                MovementType = MovementType.ProductionConsumption,
                ReferenceId = batch.Id,
                ReferenceType = nameof(ProductionBatch),
                QuantityBefore = (int)before,
                QuantityChange = -(int)required,
                QuantityAfter = (int)(before - required),
                Reason = $"Consumed for batch {batchCode}",
                CreatedByUserId = ownerUserId,
                OccurredAt = DateTime.UtcNow
            });
        }

        // Wrapper/Packaging is tracked as a raw material in this demo but is not part of
        // the purchase lot seeded above (no packaging purchase was seeded) — its recipe
        // requirement is intentionally excluded from this automatic consumption pass so
        // the demo doesn't fail on an unpurchased material. A real "Record Purchase" for
        // Wrapper/Packaging would need to precede a real production run that includes it.

        var packagingCost = energyBarRecipe.PackagingCost * scaleRatio;
        var labourCost = energyBarRecipe.LabourHours * energyBarRecipe.LabourRate * scaleRatio;
        var electricityCost = energyBarRecipe.ElectricityHours * energyBarRecipe.ElectricityRate * scaleRatio;
        var directCost = rawMaterialActualCost + packagingCost + labourCost + electricityCost;
        var overheadAmount = directCost * (energyBarRecipe.OverheadPercent / 100m);
        var salesExpenseAmount = directCost * (energyBarRecipe.SalesExpensePercent / 100m);
        var marketingExpenseAmount = directCost * (energyBarRecipe.MarketingExpensePercent / 100m);
        var totalBatchCost = directCost + overheadAmount + salesExpenseAmount + marketingExpenseAmount;

        batch.TotalBatchCost = Math.Round(totalBatchCost, 2);
        batch.UnitCostSnapshot = Math.Round(totalBatchCost / 28m, 4);

        productionLedger.Add(new InventoryLedger
        {
            TenantId = tenantId,
            ProductId = energyBar.Id,
            BatchId = batch.Id,
            MovementType = MovementType.ProductionOutput,
            ReferenceId = batch.Id,
            ReferenceType = nameof(ProductionBatch),
            QuantityBefore = 0,
            QuantityChange = 28,
            QuantityAfter = 28,
            Reason = $"Production output — batch {batchCode}",
            CreatedByUserId = ownerUserId,
            OccurredAt = DateTime.UtcNow
        });
        context.InventoryLedger.AddRange(productionLedger);
        await context.SaveChangesAsync();
        logger.LogInformation(
            "Day 2 demo: production batch {BatchCode} created — ActualYield=28, UnitCostSnapshot={UnitCost}, TotalBatchCost={TotalCost}.",
            batchCode, batch.UnitCostSnapshot, batch.TotalBatchCost);

        // ── 3. Allocate 10 units to Weekend Bazaar ──────────────────────────────────
        const decimal allocateQty = 10m;
        var centralBefore = batch.QuantityAvailable;
        batch.QuantityAvailable -= allocateQty;

        var allocation = new StockAllocation
        {
            TenantId = tenantId,
            TerminalId = bazaarTerminalId,
            AllocatedAt = DateTime.UtcNow,
            AllocatedByUserId = ownerUserId,
            Notes = "Day 2 demo allocation — seeded automatically."
        };
        context.StockAllocations.Add(allocation);
        context.StockAllocationLines.Add(new StockAllocationLine
        {
            TenantId = tenantId,
            StockAllocation = allocation,
            ProductionBatchId = batch.Id,
            QuantityAllocated = allocateQty,
            QuantityAtTerminal = allocateQty
        });

        context.InventoryLedger.AddRange(
            new InventoryLedger
            {
                TenantId = tenantId,
                ProductId = energyBar.Id,
                BatchId = batch.Id,
                MovementType = MovementType.AllocationOut,
                ReferenceId = allocation.Id,
                ReferenceType = nameof(StockAllocation),
                QuantityBefore = (int)centralBefore,
                QuantityChange = -(int)allocateQty,
                QuantityAfter = (int)batch.QuantityAvailable,
                Reason = "Allocated to Weekend Bazaar",
                CreatedByUserId = ownerUserId,
                OccurredAt = DateTime.UtcNow
            },
            new InventoryLedger
            {
                TenantId = tenantId,
                ProductId = energyBar.Id,
                BatchId = batch.Id,
                TerminalId = bazaarTerminalId,
                MovementType = MovementType.AllocationIn,
                ReferenceId = allocation.Id,
                ReferenceType = nameof(StockAllocation),
                QuantityBefore = 0,
                QuantityChange = (int)allocateQty,
                QuantityAfter = (int)allocateQty,
                Reason = $"Allocated from Central Warehouse (batch {batchCode})",
                CreatedByUserId = ownerUserId,
                OccurredAt = DateTime.UtcNow
            });

        await context.SaveChangesAsync();

        logger.LogInformation(
            "Day 2 demo chain complete: Central={Central} units, Weekend Bazaar={Bazaar} units of Energy Bar batch {BatchCode}.",
            batch.QuantityAvailable, allocateQty, batchCode);
    }
}
