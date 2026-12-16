using BoutiquePOS.Domain.Interfaces;
using BoutiquePOS.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.Inventory.GetInventoryLedger;

/// <summary>
/// NoshDesk Day 2 fix: the original (BoutiquePOS Day 1) version of this handler INNER
/// JOINed every ledger row to ProductVariants, which correctly showed boutique sales
/// movements but meant every NoshDesk movement (PurchaseReceipt, ProductionConsumption,
/// ProductionOutput, AllocationOut/In, ReturnToCentral, TerminalWaste — none of which have
/// a ProductVariantId, by design since Day 1) was silently excluded. On a NoshDesk-only
/// tenant this made the "Stock Ledger" screen show "No ledger entries found" even with
/// dozens of real rows in the table. Rewritten to fetch ledger rows first, then resolve
/// display names for whichever of ProductVariant/Product/RawMaterial each row references,
/// rather than requiring a ProductVariant to exist at all.
/// </summary>
public class GetInventoryLedger_Handler
    : IRequestHandler<GetInventoryLedger_Query, Result<List<GetInventoryLedger_Response>>>
{
    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public GetInventoryLedger_Handler(IAppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<Result<List<GetInventoryLedger_Response>>> Handle(
        GetInventoryLedger_Query request,
        CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        var query = _context.InventoryLedger.Where(l => l.TenantId == tenantId);

        if (request.ProductVariantId.HasValue)
            query = query.Where(l => l.ProductVariantId == request.ProductVariantId.Value);
        if (request.ProductId.HasValue)
            query = query.Where(l => l.ProductId == request.ProductId.Value);
        if (request.RawMaterialId.HasValue)
            query = query.Where(l => l.RawMaterialId == request.RawMaterialId.Value);
        if (request.FromDate.HasValue)
            query = query.Where(l => l.OccurredAt >= request.FromDate.Value);
        if (request.ToDate.HasValue)
            query = query.Where(l => l.OccurredAt <= request.ToDate.Value);

        var ledgerRows = await query
            .OrderByDescending(l => l.OccurredAt)
            .Select(l => new
            {
                l.Id,
                l.ProductVariantId,
                l.ProductId,
                l.RawMaterialId,
                l.TerminalId,
                l.MovementType,
                l.ReferenceId,
                l.QuantityBefore,
                l.QuantityChange,
                l.QuantityAfter,
                l.Reason,
                l.OccurredAt
            })
            .ToListAsync(cancellationToken);

        // Batch-resolve display names for whichever item types actually appear, instead of
        // a per-row lookup — same "gather ids, one query per lookup table" pattern used in
        // RawMaterial_GetAll_Handler.
        var variantIds = ledgerRows.Where(l => l.ProductVariantId.HasValue).Select(l => l.ProductVariantId!.Value).Distinct().ToList();
        var productIds = ledgerRows.Where(l => l.ProductId.HasValue).Select(l => l.ProductId!.Value).Distinct().ToList();
        var rawMaterialIds = ledgerRows.Where(l => l.RawMaterialId.HasValue).Select(l => l.RawMaterialId!.Value).Distinct().ToList();
        var terminalIds = ledgerRows.Where(l => l.TerminalId.HasValue).Select(l => l.TerminalId!.Value).Distinct().ToList();

        var variants = await _context.ProductVariants
            .Where(v => v.TenantId == tenantId && variantIds.Contains(v.Id))
            .Select(v => new { v.Id, v.Sku, ProductName = v.Product.Name })
            .ToDictionaryAsync(v => v.Id, cancellationToken);

        var products = await _context.Products
            .Where(p => p.TenantId == tenantId && productIds.Contains(p.Id))
            .Select(p => new { p.Id, p.Name })
            .ToDictionaryAsync(p => p.Id, p => p.Name, cancellationToken);

        var rawMaterials = await _context.RawMaterials
            .Where(r => r.TenantId == tenantId && rawMaterialIds.Contains(r.Id))
            .Select(r => new { r.Id, r.Name })
            .ToDictionaryAsync(r => r.Id, r => r.Name, cancellationToken);

        var terminals = await _context.Terminals
            .Where(t => t.TenantId == tenantId && terminalIds.Contains(t.Id))
            .Select(t => new { t.Id, t.Name })
            .ToDictionaryAsync(t => t.Id, t => t.Name, cancellationToken);

        var results = ledgerRows.Select(l =>
        {
            string itemName;
            string itemType;
            string? sku = null;

            if (l.ProductVariantId.HasValue && variants.TryGetValue(l.ProductVariantId.Value, out var variant))
            {
                itemName = variant.ProductName;
                itemType = "ProductVariant";
                sku = variant.Sku;
            }
            else if (l.ProductId.HasValue && products.TryGetValue(l.ProductId.Value, out var productName))
            {
                itemName = productName;
                itemType = "Product";
            }
            else if (l.RawMaterialId.HasValue && rawMaterials.TryGetValue(l.RawMaterialId.Value, out var materialName))
            {
                itemName = materialName;
                itemType = "RawMaterial";
            }
            else
            {
                // Defensive fallback — should not happen given the ledger is always written
                // with exactly one of these three set, but never hide a row silently.
                itemName = "(unknown item)";
                itemType = "Unknown";
            }

            return new GetInventoryLedger_Response
            {
                LedgerId = l.Id,
                ProductVariantId = l.ProductVariantId,
                Sku = sku,
                ProductId = l.ProductId,
                RawMaterialId = l.RawMaterialId,
                ProductName = itemName,
                ItemType = itemType,
                TerminalId = l.TerminalId,
                TerminalName = l.TerminalId.HasValue && terminals.TryGetValue(l.TerminalId.Value, out var terminalName) ? terminalName : null,
                MovementType = l.MovementType,
                ReferenceId = l.ReferenceId,
                QuantityBefore = l.QuantityBefore,
                QuantityChange = l.QuantityChange,
                QuantityAfter = l.QuantityAfter,
                Reason = l.Reason,
                OccurredAt = l.OccurredAt
            };
        }).ToList();

        return Result<List<GetInventoryLedger_Response>>.Success(results);
    }
}
