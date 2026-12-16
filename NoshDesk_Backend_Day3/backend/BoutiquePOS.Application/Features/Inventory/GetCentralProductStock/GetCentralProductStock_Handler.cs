using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.Inventory.GetCentralProductStock;

public class GetCentralProductStock_Handler
    : IRequestHandler<GetCentralProductStock_Query, Result<List<GetCentralProductStock_Response>>>
{
    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public GetCentralProductStock_Handler(IAppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<Result<List<GetCentralProductStock_Response>>> Handle(
        GetCentralProductStock_Query request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        // Only products that have ever been produced (have at least one batch) are shown —
        // a Standard product that's never been through Production has no finished-stock
        // concept yet on Day 2 (no batches, nothing to allocate).
        var batchStats = await _context.ProductionBatches
            .Where(b => b.TenantId == tenantId)
            .GroupBy(b => b.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                CentralStock = g.Sum(b => b.QuantityAvailable),
                BatchCount = g.Count(b => b.QuantityAvailable > 0),
                // Written as a single conditional expression (not .Where().Min()) so it
                // translates to a clean SQL MIN(CASE WHEN ... END) instead of risking an
                // EF Core client-eval fallback on a filtered aggregate over a grouping.
                NearestExpiry = g.Min(b => (b.QuantityAvailable > 0 && b.ExpiryDate != null) ? b.ExpiryDate : null)
            })
            .ToListAsync(cancellationToken);

        var productIds = batchStats.Select(b => b.ProductId).ToList();

        var allocatedStats = await _context.StockAllocationLines
            .Where(l => l.TenantId == tenantId && productIds.Contains(l.ProductionBatch.ProductId))
            .GroupBy(l => l.ProductionBatch.ProductId)
            .Select(g => new { ProductId = g.Key, Allocated = g.Sum(l => l.QuantityAtTerminal) })
            .ToDictionaryAsync(x => x.ProductId, x => x.Allocated, cancellationToken);

        var products = await _context.Products
            .Where(p => p.TenantId == tenantId && productIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, cancellationToken);

        var response = batchStats.Select(b =>
        {
            var product = products[b.ProductId];
            var allocated = allocatedStats.TryGetValue(b.ProductId, out var a) ? a : 0m;
            var total = b.CentralStock + allocated;
            return new GetCentralProductStock_Response
            {
                ProductId = b.ProductId,
                ProductName = product.Name,
                SellingUnit = product.SellingUnit.ToString(),
                CentralStock = b.CentralStock,
                AllocatedStock = allocated,
                TotalAvailable = total,
                IsLowStock = total <= product.LowStockThreshold,
                BatchCount = b.BatchCount,
                NearestExpiry = b.NearestExpiry
            };
        })
        .OrderBy(r => r.ProductName)
        .ToList();

        return Result<List<GetCentralProductStock_Response>>.Success(response);
    }
}
