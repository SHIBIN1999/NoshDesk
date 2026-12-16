using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.Recipes.GetByProduct;

public class Recipe_GetByProduct_Handler
    : IRequestHandler<Recipe_GetByProduct_Query, Result<Recipe_GetByProduct_Response?>>
{
    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public Recipe_GetByProduct_Handler(IAppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<Result<Recipe_GetByProduct_Response?>> Handle(
        Recipe_GetByProduct_Query request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        var recipe = await _context.Recipes
            .Include(r => r.Items).ThenInclude(i => i.RawMaterial)
            .Where(r => r.TenantId == tenantId && r.ProductId == request.ProductId && r.IsActiveVersion)
            .FirstOrDefaultAsync(cancellationToken);

        if (recipe is null)
            return Result<Recipe_GetByProduct_Response?>.Success(null);

        var response = new Recipe_GetByProduct_Response
        {
            Id = recipe.Id,
            ProductId = recipe.ProductId,
            Version = recipe.Version,
            StandardYield = recipe.StandardYield,
            PackagingCost = recipe.PackagingCost,
            LabourHours = recipe.LabourHours,
            LabourRate = recipe.LabourRate,
            ElectricityHours = recipe.ElectricityHours,
            ElectricityRate = recipe.ElectricityRate,
            OverheadPercent = recipe.OverheadPercent,
            SalesExpensePercent = recipe.SalesExpensePercent,
            MarketingExpensePercent = recipe.MarketingExpensePercent,
            MakingProcess = recipe.MakingProcess,
            Notes = recipe.Notes,
            CalculatedBatchCost = recipe.CalculatedBatchCost,
            CalculatedUnitCost = recipe.CalculatedUnitCost,
            GrossMarginPercent = recipe.GrossMarginPercent,
            Items = recipe.Items.Select(i => new Recipe_GetByProduct_ItemResponse
            {
                Id = i.Id,
                RawMaterialId = i.RawMaterialId,
                RawMaterialName = i.RawMaterial.Name,
                QuantityRequired = i.QuantityRequired,
                Unit = i.Unit
            }).ToList()
        };

        return Result<Recipe_GetByProduct_Response?>.Success(response);
    }
}
