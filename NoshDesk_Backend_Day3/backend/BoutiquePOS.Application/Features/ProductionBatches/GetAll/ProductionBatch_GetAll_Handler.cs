using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.ProductionBatches.GetAll;

public class ProductionBatch_GetAll_Handler
    : IRequestHandler<ProductionBatch_GetAll_Query, Result<List<ProductionBatch_GetAll_Response>>>
{
    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public ProductionBatch_GetAll_Handler(IAppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<Result<List<ProductionBatch_GetAll_Response>>> Handle(
        ProductionBatch_GetAll_Query request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        var query = _context.ProductionBatches
            .Include(b => b.Product)
            .Where(b => b.TenantId == tenantId);

        if (request.ProductId.HasValue)
            query = query.Where(b => b.ProductId == request.ProductId.Value);

        var batches = await query
            .OrderByDescending(b => b.ManufactureDate)
            .Select(b => new ProductionBatch_GetAll_Response
            {
                Id = b.Id,
                BatchCode = b.BatchCode,
                ProductId = b.ProductId,
                ProductName = b.Product.Name,
                ActualYield = b.ActualYield,
                QuantityAvailable = b.QuantityAvailable,
                ManufactureDate = b.ManufactureDate,
                ExpiryDate = b.ExpiryDate,
                UnitCostSnapshot = b.UnitCostSnapshot,
                TotalBatchCost = b.TotalBatchCost,
                Status = b.Status.ToString()
            })
            .ToListAsync(cancellationToken);

        return Result<List<ProductionBatch_GetAll_Response>>.Success(batches);
    }
}
