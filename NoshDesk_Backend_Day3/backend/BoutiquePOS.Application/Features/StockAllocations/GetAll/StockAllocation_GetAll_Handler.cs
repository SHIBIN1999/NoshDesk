using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.StockAllocations.GetAll;

public class StockAllocation_GetAll_Handler
    : IRequestHandler<StockAllocation_GetAll_Query, Result<List<StockAllocation_GetAll_Response>>>
{
    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public StockAllocation_GetAll_Handler(IAppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<Result<List<StockAllocation_GetAll_Response>>> Handle(
        StockAllocation_GetAll_Query request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        var query = _context.StockAllocationLines
            .Include(l => l.StockAllocation).ThenInclude(a => a.Terminal)
            .Include(l => l.ProductionBatch).ThenInclude(b => b.Product)
            .Where(l => l.TenantId == tenantId);

        if (request.TerminalId.HasValue)
            query = query.Where(l => l.StockAllocation.TerminalId == request.TerminalId.Value);

        if (request.CurrentOnly)
            query = query.Where(l => l.QuantityAtTerminal > 0);

        var lines = await query
            .OrderByDescending(l => l.StockAllocation.AllocatedAt)
            .Select(l => new StockAllocation_GetAll_Response
            {
                StockAllocationLineId = l.Id,
                TerminalId = l.StockAllocation.TerminalId,
                TerminalName = l.StockAllocation.Terminal.Name,
                ProductId = l.ProductionBatch.ProductId,
                ProductName = l.ProductionBatch.Product.Name,
                ProductionBatchId = l.ProductionBatchId,
                BatchCode = l.ProductionBatch.BatchCode,
                AllocatedAt = l.StockAllocation.AllocatedAt,
                QuantityAllocated = l.QuantityAllocated,
                QuantitySold = l.QuantitySold,
                QuantityReturned = l.QuantityReturned,
                QuantityWasted = l.QuantityWasted,
                QuantityAtTerminal = l.QuantityAtTerminal,
                IsReconciled = (l.QuantitySold + l.QuantityReturned + l.QuantityWasted + l.QuantityAtTerminal) == l.QuantityAllocated
            })
            .ToListAsync(cancellationToken);

        return Result<List<StockAllocation_GetAll_Response>>.Success(lines);
    }
}
