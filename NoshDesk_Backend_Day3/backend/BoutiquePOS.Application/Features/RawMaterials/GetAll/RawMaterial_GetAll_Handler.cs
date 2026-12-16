using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.RawMaterials.GetAll;

public class RawMaterial_GetAll_Handler
    : IRequestHandler<RawMaterial_GetAll_Query, Result<List<RawMaterial_GetAll_Response>>>
{
    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public RawMaterial_GetAll_Handler(IAppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<Result<List<RawMaterial_GetAll_Response>>> Handle(
        RawMaterial_GetAll_Query request,
        CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        var query = _context.RawMaterials.Where(r => r.TenantId == tenantId);

        if (request.IsActive.HasValue)
            query = query.Where(r => r.IsActive == request.IsActive.Value);

        var materials = await query.OrderBy(r => r.Name).ToListAsync(cancellationToken);
        var materialIds = materials.Select(m => m.Id).ToList();

        // Stock is always derived by summing remaining quantity across purchase lots —
        // never stored as an editable number on RawMaterial itself.
        var stockByMaterial = await _context.PurchaseLotItems
            .Where(i => i.TenantId == tenantId && materialIds.Contains(i.RawMaterialId))
            .GroupBy(i => i.RawMaterialId)
            .Select(g => new { RawMaterialId = g.Key, Stock = g.Sum(i => i.QuantityRemaining) })
            .ToDictionaryAsync(x => x.RawMaterialId, x => x.Stock, cancellationToken);

        // NoshDesk Day 2 — latest landed cost + last purchase date, from the most recent
        // PurchaseLot (by PurchaseDate) that has a line for this material.
        var latestPurchases = await _context.PurchaseLotItems
            .Where(i => i.TenantId == tenantId && materialIds.Contains(i.RawMaterialId))
            .Select(i => new { i.RawMaterialId, i.LandedUnitCost, i.PurchaseLot.PurchaseDate })
            .ToListAsync(cancellationToken);

        var latestByMaterial = latestPurchases
            .GroupBy(x => x.RawMaterialId)
            .ToDictionary(
                g => g.Key,
                g => g.OrderByDescending(x => x.PurchaseDate).First());

        var response = materials.Select(m =>
        {
            var stock = stockByMaterial.TryGetValue(m.Id, out var s) ? s : 0m;
            var latest = latestByMaterial.TryGetValue(m.Id, out var l) ? l : null;
            return new RawMaterial_GetAll_Response
            {
                Id = m.Id,
                Name = m.Name,
                Category = m.Category,
                Unit = m.Unit,
                ReorderLevel = m.ReorderLevel,
                CurrentStock = stock,
                IsLowStock = stock <= m.ReorderLevel,
                IsActive = m.IsActive,
                CreatedAt = m.CreatedAt,
                LatestLandedCost = latest?.LandedUnitCost,
                LastPurchaseDate = latest?.PurchaseDate
            };
        }).ToList();

        return Result<List<RawMaterial_GetAll_Response>>.Success(response);
    }
}
