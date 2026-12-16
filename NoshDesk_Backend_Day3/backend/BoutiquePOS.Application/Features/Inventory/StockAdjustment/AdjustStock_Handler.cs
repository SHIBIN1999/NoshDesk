using BoutiquePOS.Domain.Entities.Inventory;
using BoutiquePOS.Domain.Enums;
using BoutiquePOS.Domain.Interfaces;
using BoutiquePOS.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.Inventory.StockAdjustment;

public class AdjustStock_Handler : IRequestHandler<AdjustStock_Command, Result<AdjustStock_Response>>
{
    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserContext _currentUserContext;

    public AdjustStock_Handler(
        IAppDbContext context,
        ITenantContext tenantContext,
        ICurrentUserContext currentUserContext)
    {
        _context = context;
        _tenantContext = tenantContext;
        _currentUserContext = currentUserContext;
    }

    public async Task<Result<AdjustStock_Response>> Handle(
        AdjustStock_Command request,
        CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        // Verify variant belongs to this tenant
        var variantExists = await _context.ProductVariants
            .AnyAsync(v => v.Id == request.ProductVariantId &&
                           v.TenantId == tenantId &&
                           v.IsActive,
                      cancellationToken);

        if (!variantExists)
            return Result<AdjustStock_Response>.Failure(
                "Product variant not found or is inactive.");

        // Fetch current stock
        var inventoryStock = await _context.InventoryStocks
            .FirstOrDefaultAsync(s => s.TenantId == tenantId &&
                                       s.ProductVariantId == request.ProductVariantId,
                                 cancellationToken);

        var currentQty = inventoryStock?.QuantityOnHand ?? 0;

        // Guard: prevent negative stock for reductive adjustments
        if (request.QuantityChange < 0)
        {
            var projectedQty = currentQty + request.QuantityChange;
            if (projectedQty < 0)
                return Result<AdjustStock_Response>.Failure(
                    $"Insufficient stock. Current quantity is {currentQty}. " +
                    $"Adjustment of {request.QuantityChange} would result in negative stock.");
        }

        var adjustedAt = DateTime.UtcNow;

        // 1. Create StockAdjustment record
        var adjustment = new Domain.Entities.Inventory.StockAdjustment
        {
            TenantId = tenantId,
            ProductVariantId = request.ProductVariantId,
            AdjustmentType = request.AdjustmentType,
            QuantityChange = request.QuantityChange,
            Reason = request.Reason.Trim(),
            AdjustedByUserId = _currentUserContext.UserId,
            AdjustedAt = adjustedAt
        };

        _context.StockAdjustments.Add(adjustment);

        // 2. Upsert InventoryStock
        int quantityBefore;

        if (inventoryStock is null)
        {
            quantityBefore = 0;
            inventoryStock = new Domain.Entities.Inventory.InventoryStock
            {
                TenantId = tenantId,
                ProductVariantId = request.ProductVariantId,
                QuantityOnHand = request.QuantityChange,
                LastUpdatedAt = adjustedAt
            };
            _context.InventoryStocks.Add(inventoryStock);
        }
        else
        {
            quantityBefore = inventoryStock.QuantityOnHand;
            inventoryStock.QuantityOnHand += request.QuantityChange;
            inventoryStock.LastUpdatedAt = adjustedAt;
            inventoryStock.UpdatedAt = adjustedAt;
        }

        // 3. Write immutable ledger row
        var ledgerEntry = new InventoryLedger
        {
            TenantId = tenantId,
            ProductVariantId = request.ProductVariantId,
            MovementType = MovementType.Adjustment,
            ReferenceId = adjustment.Id,
            QuantityBefore = quantityBefore,
            QuantityChange = request.QuantityChange,
            QuantityAfter = inventoryStock.QuantityOnHand,
            Reason = $"{request.AdjustmentType}: {request.Reason.Trim()}",
            CreatedByUserId = _currentUserContext.UserId,
            OccurredAt = adjustedAt
        };

        _context.InventoryLedger.Add(ledgerEntry);

        // 4. Persist all three atomically
        await _context.SaveChangesAsync(cancellationToken);

        return Result<AdjustStock_Response>.Success(new AdjustStock_Response
        {
            AdjustmentId = adjustment.Id,
            ProductVariantId = adjustment.ProductVariantId,
            AdjustmentType = adjustment.AdjustmentType,
            QuantityChange = adjustment.QuantityChange,
            UpdatedQuantityOnHand = inventoryStock.QuantityOnHand,
            Reason = adjustment.Reason,
            AdjustedAt = adjustment.AdjustedAt
        });
    }
}
