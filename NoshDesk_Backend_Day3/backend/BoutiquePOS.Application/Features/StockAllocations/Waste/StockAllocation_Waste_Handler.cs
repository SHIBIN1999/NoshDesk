using BoutiquePOS.Application.Common;
using BoutiquePOS.Application.Features.StockAllocations.Return;
using BoutiquePOS.Domain.Entities.Inventory;
using BoutiquePOS.Domain.Entities.Production;
using BoutiquePOS.Domain.Enums;
using BoutiquePOS.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.StockAllocations.Waste;

public class StockAllocation_Waste_Handler
    : IRequestHandler<StockAllocation_Waste_Command, Result<StockAllocation_ReconcileResponse>>
{
    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserContext _currentUserContext;

    public StockAllocation_Waste_Handler(
        IAppDbContext context, ITenantContext tenantContext, ICurrentUserContext currentUserContext)
    {
        _context = context;
        _tenantContext = tenantContext;
        _currentUserContext = currentUserContext;
    }

    public async Task<Result<StockAllocation_ReconcileResponse>> Handle(
        StockAllocation_Waste_Command request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        var line = await _context.StockAllocationLines
            .Include(l => l.ProductionBatch)
            .Include(l => l.StockAllocation)
            .FirstOrDefaultAsync(l => l.Id == request.StockAllocationLineId && l.TenantId == tenantId, cancellationToken);
        if (line is null)
            return Result<StockAllocation_ReconcileResponse>.Failure("Allocation line not found.");

        if (line.QuantityAtTerminal < request.Quantity)
            return Result<StockAllocation_ReconcileResponse>.Failure(
                $"Only {line.QuantityAtTerminal} units are at the terminal for this allocation; cannot waste {request.Quantity}.");

        line.QuantityWasted += request.Quantity;
        line.QuantityAtTerminal -= request.Quantity;

        // Allocation invariant guard — see StockAllocation_Return_Handler for the same check.
        var reconciled = line.QuantitySold + line.QuantityReturned + line.QuantityWasted + line.QuantityAtTerminal;
        if (reconciled != line.QuantityAllocated)
            return Result<StockAllocation_ReconcileResponse>.Failure(
                $"Allocation reconciliation failed for line {line.Id}: Allocated={line.QuantityAllocated} but Sold+Returned+Wasted+AtTerminal={reconciled}.");

        var batch = line.ProductionBatch;
        var terminalId = line.StockAllocation.TerminalId;
        var terminalStockAfter = await _context.StockAllocationLines
            .Where(l => l.TenantId == tenantId && l.StockAllocation.TerminalId == terminalId
                     && l.ProductionBatch.ProductId == batch.ProductId)
            .SumAsync(l => (decimal?)l.QuantityAtTerminal, cancellationToken) ?? 0m;
        var terminalStockBefore = terminalStockAfter + request.Quantity;

        // Single leg only — stock is destroyed, not moved to Central.
        _context.InventoryLedger.Add(new InventoryLedger
        {
            TenantId = tenantId,
            ProductId = batch.ProductId,
            BatchId = batch.Id,
            TerminalId = terminalId,
            MovementType = MovementType.TerminalWaste,
            ReferenceId = line.Id,
            ReferenceType = nameof(StockAllocationLine),
            QuantityBefore = (int)Math.Round(terminalStockBefore),
            QuantityChange = -(int)Math.Round(request.Quantity),
            QuantityAfter = (int)Math.Round(terminalStockAfter),
            Reason = request.Reason,
            CreatedByUserId = _currentUserContext.UserId,
            OccurredAt = DateTime.UtcNow
        });

        await _context.SaveChangesAsync(cancellationToken);

        return Result<StockAllocation_ReconcileResponse>.Success(new StockAllocation_ReconcileResponse
        {
            StockAllocationLineId = line.Id,
            QuantityAllocated = line.QuantityAllocated,
            QuantitySold = line.QuantitySold,
            QuantityReturned = line.QuantityReturned,
            QuantityWasted = line.QuantityWasted,
            QuantityAtTerminal = line.QuantityAtTerminal,
            CentralStockAfter = batch.QuantityAvailable
        });
    }
}
