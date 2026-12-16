using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Entities.Production;
using BoutiquePOS.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.Recipes.Upsert;

public class Recipe_Upsert_Handler : IRequestHandler<Recipe_Upsert_Command, Result<Recipe_Upsert_Response>>
{
    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public Recipe_Upsert_Handler(IAppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<Result<Recipe_Upsert_Response>> Handle(
        Recipe_Upsert_Command request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == request.ProductId && p.TenantId == tenantId, cancellationToken);
        if (product is null)
            return Result<Recipe_Upsert_Response>.Failure("Product not found.");

        var recipe = await _context.Recipes
            .Include(r => r.Items)
            .FirstOrDefaultAsync(r => r.TenantId == tenantId && r.ProductId == request.ProductId && r.IsActiveVersion,
                cancellationToken);

        if (recipe is null)
        {
            recipe = new Recipe
            {
                TenantId = tenantId,
                ProductId = request.ProductId,
                Version = 1,
                IsActiveVersion = true
            };
            _context.Recipes.Add(recipe);
        }
        else
        {
            // Day 1: edit in place. Existing lines are replaced wholesale — simplest correct
            // behaviour for a "basic Recipe tab"; see class doc comment re: Day 2/3 versioning.
            //
            // NoshDesk Day 2 fix: only call recipe.Items.Clear() here — do NOT also call
            // _context.RecipeItems.Remove(existingItem) on the same entities. RecipeItem has
            // a required (non-nullable) FK to Recipe with OnDelete(DeleteBehavior.Cascade)
            // configured, so EF Core's change tracker already detects and deletes orphaned
            // children automatically once they're no longer referenced by recipe.Items.
            // Calling both .Remove() AND .Clear() marks the same rows for deletion two
            // different ways in the same SaveChanges call, which corrupts EF's tracking and
            // produced "DbUpdateConcurrencyException: expected to affect 1 row(s), but
            // actually affected 0 row(s)" on every recipe re-save.
            recipe.Items.Clear();
        }

        recipe.StandardYield = request.StandardYield;
        recipe.PackagingCost = request.PackagingCost;
        recipe.LabourHours = request.LabourHours;
        recipe.LabourRate = request.LabourRate;
        recipe.ElectricityHours = request.ElectricityHours;
        recipe.ElectricityRate = request.ElectricityRate;
        recipe.OverheadPercent = request.OverheadPercent;
        recipe.SalesExpensePercent = request.SalesExpensePercent;
        recipe.MarketingExpensePercent = request.MarketingExpensePercent;
        recipe.MakingProcess = request.MakingProcess;
        recipe.Notes = request.Notes;
        recipe.UpdatedAt = DateTime.UtcNow;

        // Raw-material cost lookup: LandedUnitCost of the most recently PURCHASED lot per
        // material (by PurchaseLot.PurchaseDate — "the current effective landed cost" per
        // Day 2 spec §5), not by row-creation order. Falls back to 0 when a material has
        // never been purchased.
        var rawMaterialIds = request.Items.Select(i => i.RawMaterialId).Distinct().ToList();
        var latestCosts = await _context.PurchaseLotItems
            .Where(i => i.TenantId == tenantId && rawMaterialIds.Contains(i.RawMaterialId))
            .Select(i => new { i.RawMaterialId, i.LandedUnitCost, i.PurchaseLot.PurchaseDate })
            .ToListAsync(cancellationToken);
        var latestCostByMaterial = latestCosts
            .GroupBy(x => x.RawMaterialId)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.PurchaseDate).First().LandedUnitCost);

        decimal rawMaterialCost = 0m;
        foreach (var item in request.Items)
        {
            var recipeItem = new RecipeItem
            {
                TenantId = tenantId,
                RawMaterialId = item.RawMaterialId,
                QuantityRequired = item.QuantityRequired,
                Unit = item.Unit
            };
            // NoshDesk Day 2 fix (second issue, same symptom): new RecipeItems must be
            // explicitly added to the DbSet, not only to recipe.Items. Every RecipeItem
            // already has a real (non-empty) Id at this point — Guid.NewGuid() ran the
            // moment the object was constructed, a pattern used throughout this codebase.
            // When a NEW child with an already-non-default key is attached only via
            // navigation-collection fixup on an Unchanged (already-loaded, not newly
            // Add()-ed) parent, EF Core cannot tell "brand new" apart from "already exists,
            // just re-attached" and defaults to Modified — generating an UPDATE for a row
            // that was never inserted, which matches 0 rows and throws exactly the same
            // DbUpdateConcurrencyException as the earlier bug, for a different reason. This
            // only showed up on EDITING an existing recipe (parent state Unchanged), never
            // on creating the first one (parent state Added, whose children correctly
            // cascade to Added too) — which is why the very first save worked.
            recipe.Items.Add(recipeItem);
            _context.RecipeItems.Add(recipeItem);

            var unitCost = latestCostByMaterial.TryGetValue(item.RawMaterialId, out var c) ? c : 0m;
            rawMaterialCost += unitCost * item.QuantityRequired;
        }

        // ── Recipe Cost Summary (Day 2 spec §5) ─────────────────────────────
        //   Ingredient Cost + Packaging + Labour + Electricity
        //   + Overhead% + Sales Expense% + Marketing Expense%      (each % of the direct-cost subtotal)
        //   ------------------------------------------------------
        //   = Batch Cost
        //   Batch Cost / Standard Yield = Cost Per Sellable Unit
        //   Gross Margin % = (Selling Price - Unit Cost) / Selling Price * 100
        var labourCost = recipe.LabourHours * recipe.LabourRate;
        var electricityCost = recipe.ElectricityHours * recipe.ElectricityRate;
        var directCost = rawMaterialCost + recipe.PackagingCost + labourCost + electricityCost;

        var overheadAmount = directCost * (recipe.OverheadPercent / 100m);
        var salesExpenseAmount = directCost * (recipe.SalesExpensePercent / 100m);
        var marketingExpenseAmount = directCost * (recipe.MarketingExpensePercent / 100m);

        var batchCost = directCost + overheadAmount + salesExpenseAmount + marketingExpenseAmount;

        recipe.CalculatedBatchCost = Math.Round(batchCost, 2);
        recipe.CalculatedUnitCost = recipe.StandardYield > 0
            ? Math.Round(batchCost / recipe.StandardYield, 4)
            : 0m;

        recipe.GrossMarginPercent = product.SellingPrice > 0
            ? Math.Round((product.SellingPrice - recipe.CalculatedUnitCost) / product.SellingPrice * 100m, 2)
            : 0m;

        await _context.SaveChangesAsync(cancellationToken);

        return Result<Recipe_Upsert_Response>.Success(new Recipe_Upsert_Response
        {
            Id = recipe.Id,
            ProductId = recipe.ProductId,
            CalculatedBatchCost = recipe.CalculatedBatchCost,
            CalculatedUnitCost = recipe.CalculatedUnitCost,
            GrossMarginPercent = recipe.GrossMarginPercent
        });
    }
}
