using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Entities.Inventory;
using BoutiquePOS.Domain.Enums;
using BoutiquePOS.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.RawMaterials.Waste;

public class RawMaterial_Waste_Handler
    : IRequestHandler<RawMaterial_Waste_Command, Result<RawMaterial_Waste_Response>>
{
    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserContext _currentUserContext;

    public RawMaterial_Waste_Handler(
        IAppDbContext context, ITenantContext tenantContext, ICurrentUserContext currentUserContext)
    {
        _context = context;
        _tenantContext = tenantContext;
        _currentUserContext = currentUserContext;
    }

    public async Task<Result<RawMaterial_Waste_Response>> Handle(
        RawMaterial_Waste_Command request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        var material = await _context.RawMaterials
            .FirstOrDefaultAsync(r => r.Id == request.RawMaterialId && r.TenantId == tenantId, cancellationToken);
        if (material is null)
            return Result<RawMaterial_Waste_Response>.Failure("Raw material not found.");

        // FEFO consumption order — see class doc comment.
        var lots = await _context.PurchaseLotItems
            .Where(pli => pli.TenantId == tenantId && pli.RawMaterialId == request.RawMaterialId && pli.QuantityRemaining > 0)
            .OrderBy(pli => pli.ExpiryDate == null)
            .ThenBy(pli => pli.ExpiryDate)
            .ThenBy(pli => pli.CreatedAt)
            .ToListAsync(cancellationToken);

        var stockBefore = lots.Sum(l => l.QuantityRemaining);

        // Validate BEFORE mutating anything — a clean failure with zero partial changes.
        if (stockBefore < request.Quantity)
            return Result<RawMaterial_Waste_Response>.Failure(
                $"Insufficient stock: {material.Name} has {stockBefore} {material.Unit} available, but {request.Quantity} was requested to waste.");

        var remainingToWaste = request.Quantity;
        var lotsAffected = 0;
        var ledgerEntries = new List<InventoryLedger>();
        var runningStock = stockBefore;

        foreach (var lot in lots)
        {
            if (remainingToWaste <= 0) break;

            var takeFromLot = Math.Min(lot.QuantityRemaining, remainingToWaste);
            lot.QuantityRemaining -= takeFromLot;
            remainingToWaste -= takeFromLot;
            lotsAffected++;

            var before = runningStock;
            runningStock -= takeFromLot;

            ledgerEntries.Add(new InventoryLedger
            {
                TenantId = tenantId,
                RawMaterialId = request.RawMaterialId,
                PurchaseLotId = lot.PurchaseLotId,
                MovementType = MovementType.RawMaterialWaste,
                ReferenceId = lot.PurchaseLotId,
                ReferenceType = "PurchaseLotItem",
                QuantityBefore = (int)Math.Round(before),
                QuantityChange = -(int)Math.Round(takeFromLot),
                QuantityAfter = (int)Math.Round(runningStock),
                Reason = request.Reason,
                CreatedByUserId = _currentUserContext.UserId,
                OccurredAt = request.WasteDate ?? DateTime.UtcNow
            });
        }

        _context.InventoryLedger.AddRange(ledgerEntries);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<RawMaterial_Waste_Response>.Success(new RawMaterial_Waste_Response
        {
            RawMaterialId = request.RawMaterialId,
            QuantityWasted = request.Quantity,
            StockBefore = stockBefore,
            StockAfter = runningStock,
            LotsAffected = lotsAffected
        });
    }
}
