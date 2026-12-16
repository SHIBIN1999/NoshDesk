using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Entities.Inventory;
using BoutiquePOS.Domain.Entities.Production;
using BoutiquePOS.Domain.Enums;
using BoutiquePOS.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.StockAllocations.Allocate;

public class StockAllocation_Allocate_Handler
    : IRequestHandler<StockAllocation_Allocate_Command, Result<StockAllocation_Allocate_Response>>
{
    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserContext _currentUserContext;

    public StockAllocation_Allocate_Handler(
        IAppDbContext context, ITenantContext tenantContext, ICurrentUserContext currentUserContext)
    {
        _context = context;
        _tenantContext = tenantContext;
        _currentUserContext = currentUserContext;
    }

    public async Task<Result<StockAllocation_Allocate_Response>> Handle(
        StockAllocation_Allocate_Command request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        var terminal = await _context.Terminals
            .FirstOrDefaultAsync(t => t.Id == request.TerminalId && t.TenantId == tenantId, cancellationToken);
        if (terminal is null)
            return Result<StockAllocation_Allocate_Response>.Failure("Terminal not found.");

        var batch = await _context.ProductionBatches
            .FirstOrDefaultAsync(b => b.Id == request.ProductionBatchId && b.TenantId == tenantId, cancellationToken);
        if (batch is null)
            return Result<StockAllocation_Allocate_Response>.Failure("Production batch not found.");

        // Validate BEFORE any mutation.
        if (batch.QuantityAvailable < request.Quantity)
            return Result<StockAllocation_Allocate_Response>.Failure(
                $"Only {batch.QuantityAvailable} units of batch {batch.BatchCode} remain at Central Warehouse; cannot allocate {request.Quantity}.");

        var centralBefore = batch.QuantityAvailable;
        batch.QuantityAvailable -= request.Quantity;

        // Prior terminal stock of this product (any batch) at this terminal — for an
        // accurate QuantityBefore/After on the terminal-arriving ledger leg.
        var terminalStockBefore = await _context.StockAllocationLines
            .Where(l => l.TenantId == tenantId
                     && l.StockAllocation.TerminalId == request.TerminalId
                     && l.ProductionBatch.ProductId == batch.ProductId)
            .SumAsync(l => (decimal?)l.QuantityAtTerminal, cancellationToken) ?? 0m;

        var allocation = new StockAllocation
        {
            TenantId = tenantId,
            TerminalId = request.TerminalId,
            AllocatedAt = DateTime.UtcNow,
            AllocatedByUserId = _currentUserContext.UserId,
            Notes = request.Notes
        };
        _context.StockAllocations.Add(allocation);

        var line = new StockAllocationLine
        {
            TenantId = tenantId,
            StockAllocation = allocation,
            ProductionBatchId = batch.Id,
            QuantityAllocated = request.Quantity,
            QuantitySold = 0,
            QuantityReturned = 0,
            QuantityWasted = 0,
            QuantityAtTerminal = request.Quantity
        };
        _context.StockAllocationLines.Add(line);

        // Two-legged ledger movement: Central leg (TerminalId = null, stock leaving) and
        // Terminal leg (TerminalId set, stock arriving) — keeps the ledger fully traceable
        // from either "where did Central's stock go" or "where did this terminal's stock
        // come from" without needing to special-case a null-location row.
        _context.InventoryLedger.AddRange(
            new InventoryLedger
            {
                TenantId = tenantId,
                ProductId = batch.ProductId,
                BatchId = batch.Id,
                MovementType = MovementType.AllocationOut,
                ReferenceId = allocation.Id,
                ReferenceType = nameof(StockAllocation),
                QuantityBefore = (int)Math.Round(centralBefore),
                QuantityChange = -(int)Math.Round(request.Quantity),
                QuantityAfter = (int)Math.Round(batch.QuantityAvailable),
                Reason = $"Allocated to {terminal.Name}",
                CreatedByUserId = _currentUserContext.UserId,
                OccurredAt = DateTime.UtcNow
            },
            new InventoryLedger
            {
                TenantId = tenantId,
                ProductId = batch.ProductId,
                BatchId = batch.Id,
                TerminalId = terminal.Id,
                MovementType = MovementType.AllocationIn,
                ReferenceId = allocation.Id,
                ReferenceType = nameof(StockAllocation),
                QuantityBefore = (int)Math.Round(terminalStockBefore),
                QuantityChange = (int)Math.Round(request.Quantity),
                QuantityAfter = (int)Math.Round(terminalStockBefore + request.Quantity),
                Reason = $"Allocated from Central Warehouse (batch {batch.BatchCode})",
                CreatedByUserId = _currentUserContext.UserId,
                OccurredAt = DateTime.UtcNow
            });

        await _context.SaveChangesAsync(cancellationToken);

        return Result<StockAllocation_Allocate_Response>.Success(new StockAllocation_Allocate_Response
        {
            StockAllocationLineId = line.Id,
            TerminalName = terminal.Name,
            BatchCode = batch.BatchCode,
            QuantityAllocated = request.Quantity,
            CentralStockBefore = centralBefore,
            CentralStockAfter = batch.QuantityAvailable,
            TerminalStockAfter = request.Quantity
        });
    }
}
