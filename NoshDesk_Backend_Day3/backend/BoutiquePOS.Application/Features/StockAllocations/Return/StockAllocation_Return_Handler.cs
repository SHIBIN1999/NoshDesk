using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Entities.Inventory;
using BoutiquePOS.Domain.Entities.Production;
using BoutiquePOS.Domain.Enums;
using BoutiquePOS.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.StockAllocations.Return;

public class StockAllocation_Return_Handler
    : IRequestHandler<StockAllocation_Return_Command, Result<StockAllocation_ReconcileResponse>>
{
    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserContext _currentUserContext;

    public StockAllocation_Return_Handler(
        IAppDbContext context, ITenantContext tenantContext, ICurrentUserContext currentUserContext)
    {
        _context = context;
        _tenantContext = tenantContext;
        _currentUserContext = currentUserContext;
    }

    public async Task<Result<StockAllocation_ReconcileResponse>> Handle(
        StockAllocation_Return_Command request, CancellationToken cancellationToken)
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
                $"Only {line.QuantityAtTerminal} units are at the terminal for this allocation; cannot return {request.Quantity}.");

        line.QuantityReturned += request.Quantity;
        line.QuantityAtTerminal -= request.Quantity;

        // NoshDesk Day 1 allocation invariant (see StockAllocationLine.cs):
        //   Allocated == Sold + Returned + Wasted + AtTerminal
        // Guarded explicitly rather than trusted implicitly, per Day 2 spec §10:
        // "If a discrepancy exists, show it as a validation error."
        var reconciled = line.QuantitySold + line.QuantityReturned + line.QuantityWasted + line.QuantityAtTerminal;
        if (reconciled != line.QuantityAllocated)
            return Result<StockAllocation_ReconcileResponse>.Failure(
                $"Allocation reconciliation failed for line {line.Id}: Allocated={line.QuantityAllocated} but Sold+Returned+Wasted+AtTerminal={reconciled}.");

        var batch = line.ProductionBatch;
        var centralBefore = batch.QuantityAvailable;
        batch.QuantityAvailable += request.Quantity;

        var terminalId = line.StockAllocation.TerminalId;
        var terminalStockBefore = await _context.StockAllocationLines
            .Where(l => l.TenantId == tenantId && l.StockAllocation.TerminalId == terminalId
                     && l.ProductionBatch.ProductId == batch.ProductId)
            .SumAsync(l => (decimal?)l.QuantityAtTerminal, cancellationToken) ?? 0m;
        // terminalStockBefore already reflects the just-applied decrement (line is tracked
        // in-memory); add back request.Quantity to report the true pre-return figure.
        var terminalBeforeReturn = terminalStockBefore + request.Quantity;

        _context.InventoryLedger.AddRange(
            new InventoryLedger
            {
                TenantId = tenantId,
                ProductId = batch.ProductId,
                BatchId = batch.Id,
                TerminalId = terminalId,
                MovementType = MovementType.ReturnToCentral,
                ReferenceId = line.Id,
                ReferenceType = nameof(StockAllocationLine),
                QuantityBefore = (int)Math.Round(terminalBeforeReturn),
                QuantityChange = -(int)Math.Round(request.Quantity),
                QuantityAfter = (int)Math.Round(terminalStockBefore),
                Reason = request.Notes ?? "Returned to Central Warehouse",
                CreatedByUserId = _currentUserContext.UserId,
                OccurredAt = DateTime.UtcNow
            },
            new InventoryLedger
            {
                TenantId = tenantId,
                ProductId = batch.ProductId,
                BatchId = batch.Id,
                MovementType = MovementType.ReturnToCentral,
                ReferenceId = line.Id,
                ReferenceType = nameof(StockAllocationLine),
                QuantityBefore = (int)Math.Round(centralBefore),
                QuantityChange = (int)Math.Round(request.Quantity),
                QuantityAfter = (int)Math.Round(batch.QuantityAvailable),
                Reason = request.Notes ?? "Returned from terminal",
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
