using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Entities.Inventory;
using BoutiquePOS.Domain.Entities.Production;
using BoutiquePOS.Domain.Enums;
using BoutiquePOS.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.ProductionBatches.Create;

public class ProductionBatch_Create_Handler
    : IRequestHandler<ProductionBatch_Create_Command, Result<ProductionBatch_Create_Response>>
{
    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserContext _currentUserContext;

    public ProductionBatch_Create_Handler(
        IAppDbContext context, ITenantContext tenantContext, ICurrentUserContext currentUserContext)
    {
        _context = context;
        _tenantContext = tenantContext;
        _currentUserContext = currentUserContext;
    }

    public async Task<Result<ProductionBatch_Create_Response>> Handle(
        ProductionBatch_Create_Command request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == request.ProductId && p.TenantId == tenantId, cancellationToken);
        if (product is null)
            return Result<ProductionBatch_Create_Response>.Failure("Product not found.");

        Recipe? recipe = null;
        if (request.UseRecipe)
        {
            recipe = await _context.Recipes
                .Include(r => r.Items).ThenInclude(i => i.RawMaterial)
                .FirstOrDefaultAsync(r => r.TenantId == tenantId && r.ProductId == request.ProductId && r.IsActiveVersion,
                    cancellationToken);
            if (recipe is null)
                return Result<ProductionBatch_Create_Response>.Failure(
                    "This product has no active recipe. Use manual cost entry instead, or create a recipe first.");
            if (recipe.StandardYield <= 0)
                return Result<ProductionBatch_Create_Response>.Failure(
                    "The active recipe's standard yield must be greater than zero before it can be used for production.");
        }

        // ── Step 1: Validate BEFORE touching any tracked entity ─────────────
        // "The batch must fail cleanly and create no partial stock changes" (Day 2 spec §7).
        // Everything in this block is read-only; nothing is added to the change tracker
        // until every check below has passed.
        var scaleRatio = recipe is not null ? request.ActualYield / recipe.StandardYield : 1m;

        // Required quantity per raw material, scaled from the recipe's standard yield to
        // this batch's actual yield.
        var requiredByMaterial = recipe?.Items.ToDictionary(
            i => i.RawMaterialId,
            i => i.QuantityRequired * scaleRatio) ?? new Dictionary<Guid, decimal>();

        var lotsByMaterial = new Dictionary<Guid, List<PurchaseLotItem>>();
        if (recipe is not null)
        {
            var materialIds = requiredByMaterial.Keys.ToList();

            // FEFO — same deterministic consumption order as RawMaterial_Waste_Handler.
            var candidateLots = await _context.PurchaseLotItems
                .Where(pli => pli.TenantId == tenantId && materialIds.Contains(pli.RawMaterialId) && pli.QuantityRemaining > 0)
                .OrderBy(pli => pli.ExpiryDate == null)
                .ThenBy(pli => pli.ExpiryDate)
                .ThenBy(pli => pli.CreatedAt)
                .ToListAsync(cancellationToken);

            var insufficientMaterials = new List<string>();
            foreach (var materialId in materialIds)
            {
                var lots = candidateLots.Where(l => l.RawMaterialId == materialId).ToList();
                lotsByMaterial[materialId] = lots;

                var available = lots.Sum(l => l.QuantityRemaining);
                var required = requiredByMaterial[materialId];
                if (available < required)
                {
                    var name = recipe!.Items.First(i => i.RawMaterialId == materialId).RawMaterial.Name;
                    insufficientMaterials.Add($"{name}: needs {required:0.###}, has {available:0.###}");
                }
            }

            if (insufficientMaterials.Count > 0)
            {
                return Result<ProductionBatch_Create_Response>.Failure(
                    "Insufficient raw materials for this batch — production was NOT started, no stock was changed: "
                    + string.Join("; ", insufficientMaterials));
            }
        }

        // ── Step 2: everything below only runs once every check above has passed ────

        // Batch code: {ProductCodePrefix}-{yyyyMMdd}-{seq}, unique per tenant (see
        // ProductionBatchConfiguration's unique index on (TenantId, BatchCode)).
        var datePart = request.ManufactureDate.ToString("yyyyMMdd");
        var codePrefix = new string(product.ProductCode.Where(char.IsLetterOrDigit).ToArray());
        if (codePrefix.Length > 6) codePrefix = codePrefix[..6];
        if (codePrefix.Length == 0) codePrefix = "BATCH";
        var existingCountToday = await _context.ProductionBatches
            .CountAsync(b => b.TenantId == tenantId && b.ProductId == request.ProductId
                             && b.BatchCode.StartsWith($"{codePrefix}-{datePart}-"), cancellationToken);
        var batchCode = $"{codePrefix}-{datePart}-{(existingCountToday + 1):D2}";

        var batch = new ProductionBatch
        {
            TenantId = tenantId,
            ProductId = request.ProductId,
            BatchCode = batchCode,
            RecipeId = recipe?.Id,
            ActualYield = request.ActualYield,
            ManufactureDate = request.ManufactureDate,
            ExpiryDate = product.HasExpiry && product.DefaultShelfLifeDays.HasValue
                ? request.ManufactureDate.AddDays(product.DefaultShelfLifeDays.Value)
                : null,
            ProducedByUserId = request.ProducedByUserId ?? _currentUserContext.UserId,
            Notes = request.Notes,
            QuantityAvailable = request.ActualYield,
            Status = ProductionBatchStatus.Available
        };

        var ledgerEntries = new List<InventoryLedger>();
        var consumptionResponse = new List<ProductionBatch_Create_ConsumptionResponse>();
        decimal rawMaterialActualCost = 0m;

        if (recipe is not null)
        {
            foreach (var (materialId, required) in requiredByMaterial)
            {
                var lots = lotsByMaterial[materialId];
                var materialName = recipe.Items.First(i => i.RawMaterialId == materialId).RawMaterial.Name;
                var unit = recipe.Items.First(i => i.RawMaterialId == materialId).Unit;

                var remainingToConsume = required;
                var stockBeforeMaterial = lots.Sum(l => l.QuantityRemaining);
                var runningStock = stockBeforeMaterial;

                foreach (var lot in lots)
                {
                    if (remainingToConsume <= 0) break;

                    var takeFromLot = Math.Min(lot.QuantityRemaining, remainingToConsume);
                    lot.QuantityRemaining -= takeFromLot;
                    remainingToConsume -= takeFromLot;
                    rawMaterialActualCost += takeFromLot * lot.LandedUnitCost;

                    var before = runningStock;
                    runningStock -= takeFromLot;

                    ledgerEntries.Add(new InventoryLedger
                    {
                        TenantId = tenantId,
                        RawMaterialId = materialId,
                        PurchaseLotId = lot.PurchaseLotId,
                        BatchId = batch.Id,
                        MovementType = MovementType.ProductionConsumption,
                        ReferenceId = batch.Id,
                        ReferenceType = nameof(ProductionBatch),
                        QuantityBefore = (int)Math.Round(before),
                        QuantityChange = -(int)Math.Round(takeFromLot),
                        QuantityAfter = (int)Math.Round(runningStock),
                        Reason = $"Consumed for batch {batchCode}",
                        CreatedByUserId = _currentUserContext.UserId,
                        OccurredAt = DateTime.UtcNow
                    });
                }

                consumptionResponse.Add(new ProductionBatch_Create_ConsumptionResponse
                {
                    RawMaterialId = materialId,
                    RawMaterialName = materialName,
                    QuantityConsumed = required,
                    Unit = unit,
                    StockBefore = stockBeforeMaterial,
                    StockAfter = runningStock
                });
            }
        }

        // ── Batch cost snapshot ──────────────────────────────────────────────
        // Recipe path: same formula as Recipe Cost Summary (Recipe_Upsert_Handler), but
        // using the batch's ACTUAL raw-material consumption cost and packaging/labour/
        // electricity scaled to actual yield — not the recipe's standard-yield estimate.
        // Manual path: TotalBatchCost = ManualUnitCost * ActualYield.
        decimal totalBatchCost;
        if (recipe is not null)
        {
            var packagingCost = recipe.PackagingCost * scaleRatio;
            var labourCost = recipe.LabourHours * recipe.LabourRate * scaleRatio;
            var electricityCost = recipe.ElectricityHours * recipe.ElectricityRate * scaleRatio;
            var directCost = rawMaterialActualCost + packagingCost + labourCost + electricityCost;

            var overheadAmount = directCost * (recipe.OverheadPercent / 100m);
            var salesExpenseAmount = directCost * (recipe.SalesExpensePercent / 100m);
            var marketingExpenseAmount = directCost * (recipe.MarketingExpensePercent / 100m);

            totalBatchCost = directCost + overheadAmount + salesExpenseAmount + marketingExpenseAmount;
        }
        else
        {
            totalBatchCost = request.ManualUnitCost!.Value * request.ActualYield;
        }

        batch.TotalBatchCost = Math.Round(totalBatchCost, 2);
        batch.UnitCostSnapshot = request.ActualYield > 0
            ? Math.Round(totalBatchCost / request.ActualYield, 4)
            : 0m;

        _context.ProductionBatches.Add(batch);

        // Central Warehouse finished-stock ledger entry — "add finished goods to Central
        // Warehouse" + "write ProductionOutput ledger entry" (Day 2 spec §7).
        var centralStockBefore = await _context.ProductionBatches
            .Where(b => b.TenantId == tenantId && b.ProductId == request.ProductId)
            .SumAsync(b => (decimal?)b.QuantityAvailable, cancellationToken) ?? 0m;
        var centralStockAfter = centralStockBefore + request.ActualYield;

        ledgerEntries.Add(new InventoryLedger
        {
            TenantId = tenantId,
            ProductId = request.ProductId,
            BatchId = batch.Id,
            MovementType = MovementType.ProductionOutput,
            ReferenceId = batch.Id,
            ReferenceType = nameof(ProductionBatch),
            QuantityBefore = (int)Math.Round(centralStockBefore),
            QuantityChange = (int)Math.Round(request.ActualYield),
            QuantityAfter = (int)Math.Round(centralStockAfter),
            Reason = $"Production output — batch {batchCode}",
            CreatedByUserId = _currentUserContext.UserId,
            OccurredAt = DateTime.UtcNow
        });

        _context.InventoryLedger.AddRange(ledgerEntries);

        // ── Explicit transaction ─────────────────────────────────────────────
        // A single SaveChangesAsync is already atomic (EF Core's default behaviour), but
        // this is the one Day 2 operation the spec explicitly calls out as needing "real
        // database transactions", so it is wrapped explicitly rather than relying only on
        // the implicit single-call guarantee.
        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }

        return Result<ProductionBatch_Create_Response>.Success(new ProductionBatch_Create_Response
        {
            Id = batch.Id,
            BatchCode = batch.BatchCode,
            ProductId = batch.ProductId,
            ProductName = product.Name,
            ActualYield = batch.ActualYield,
            ManufactureDate = batch.ManufactureDate,
            ExpiryDate = batch.ExpiryDate,
            UnitCostSnapshot = batch.UnitCostSnapshot,
            TotalBatchCost = batch.TotalBatchCost,
            CentralStockBefore = centralStockBefore,
            CentralStockAfter = centralStockAfter,
            Consumption = consumptionResponse
        });
    }
}
