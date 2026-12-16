using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Entities.Inventory;
using BoutiquePOS.Domain.Entities.Production;
using BoutiquePOS.Domain.Enums;
using BoutiquePOS.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.PurchaseLots.Create;

public class PurchaseLot_Create_Handler
    : IRequestHandler<PurchaseLot_Create_Command, Result<PurchaseLot_Create_Response>>
{
    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserContext _currentUserContext;

    public PurchaseLot_Create_Handler(
        IAppDbContext context, ITenantContext tenantContext, ICurrentUserContext currentUserContext)
    {
        _context = context;
        _tenantContext = tenantContext;
        _currentUserContext = currentUserContext;
    }

    public async Task<Result<PurchaseLot_Create_Response>> Handle(
        PurchaseLot_Create_Command request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        var supplier = await _context.Suppliers
            .FirstOrDefaultAsync(s => s.Id == request.SupplierId && s.TenantId == tenantId, cancellationToken);
        if (supplier is null)
            return Result<PurchaseLot_Create_Response>.Failure("Supplier not found.");

        var rawMaterialIds = request.Items.Select(i => i.RawMaterialId).Distinct().ToList();
        var rawMaterials = await _context.RawMaterials
            .Where(r => r.TenantId == tenantId && rawMaterialIds.Contains(r.Id))
            .ToDictionaryAsync(r => r.Id, cancellationToken);

        foreach (var item in request.Items)
        {
            if (!rawMaterials.ContainsKey(item.RawMaterialId))
                return Result<PurchaseLot_Create_Response>.Failure("One or more raw materials were not found.");
        }

        // ── Landed cost calculation (Day 2 spec §2) ─────────────────────────
        // Subtotal = Sum(Line Amount). Tax and delivery are prorated across lines BY LINE
        // VALUE (deterministic, documented — see docs/NOSHDESK_DATABASE_SCHEMA.md "Landed
        // cost proration"). All arithmetic below is decimal.
        var subtotal = request.Items.Sum(i => i.LineAmount);

        // Stock-before snapshot per material, taken BEFORE any lot is created, so the
        // ledger's QuantityBefore/QuantityAfter are correct even when a purchase has two
        // lines for the same raw material.
        var stockBefore = await _context.PurchaseLotItems
            .Where(pli => pli.TenantId == tenantId && rawMaterialIds.Contains(pli.RawMaterialId))
            .GroupBy(pli => pli.RawMaterialId)
            .Select(g => new { RawMaterialId = g.Key, Stock = g.Sum(x => x.QuantityRemaining) })
            .ToDictionaryAsync(x => x.RawMaterialId, x => x.Stock, cancellationToken);

        var runningStock = rawMaterials.Keys.ToDictionary(id => id, id => stockBefore.TryGetValue(id, out var s) ? s : 0m);

        var lot = new PurchaseLot
        {
            TenantId = tenantId,
            SupplierId = request.SupplierId,
            PurchaseDate = request.PurchaseDate,
            InvoiceNumber = request.InvoiceNumber,
            TaxAmount = request.TaxAmount,
            DeliveryCharge = request.DeliveryCharge,
            PaidBy = request.PaidBy,
            TotalAmount = subtotal + request.TaxAmount + request.DeliveryCharge,
            CreatedByUserId = _currentUserContext.UserId
        };
        _context.PurchaseLots.Add(lot);

        var responseItems = new List<PurchaseLot_Create_ItemResponse>();
        var ledgerEntries = new List<InventoryLedger>();

        foreach (var item in request.Items)
        {
            var material = rawMaterials[item.RawMaterialId];

            // Proportional share of this line within the purchase. When subtotal is 0
            // (all lines free/zero-cost, an edge case) each line gets an equal share so
            // tax/delivery aren't silently dropped.
            var lineShare = subtotal > 0 ? item.LineAmount / subtotal : 1m / request.Items.Count;

            var allocatedTax = Math.Round(request.TaxAmount * lineShare, 2);
            var allocatedDelivery = Math.Round(request.DeliveryCharge * lineShare, 2);
            var landedLineCost = item.LineAmount + allocatedTax + allocatedDelivery;

            var baseUnitCost = item.Quantity > 0 ? Math.Round(item.LineAmount / item.Quantity, 4) : 0m;
            var landedUnitCost = item.Quantity > 0 ? Math.Round(landedLineCost / item.Quantity, 4) : 0m;

            var lotItem = new PurchaseLotItem
            {
                TenantId = tenantId,
                PurchaseLot = lot,
                RawMaterialId = item.RawMaterialId,
                Quantity = item.Quantity,
                Unit = item.Unit,
                LineAmount = item.LineAmount,
                BaseUnitCost = baseUnitCost,
                AllocatedTax = allocatedTax,
                AllocatedDelivery = allocatedDelivery,
                LandedUnitCost = landedUnitCost,
                QuantityRemaining = item.Quantity,
                ExpiryDate = item.ExpiryDate
            };
            _context.PurchaseLotItems.Add(lotItem);

            var before = runningStock[item.RawMaterialId];
            var after = before + item.Quantity;
            runningStock[item.RawMaterialId] = after;

            // NoshDesk Day 1's InventoryLedger.QuantityBefore/Change/After are `int`
            // (documented known gap — fractional gram/ml quantities round to whole units
            // in the ledger's audit trail only; PurchaseLotItem.QuantityRemaining, the
            // actual stock figure used everywhere else, stays full-precision decimal).
            ledgerEntries.Add(new InventoryLedger
            {
                TenantId = tenantId,
                RawMaterialId = item.RawMaterialId,
                MovementType = MovementType.PurchaseReceipt,
                ReferenceId = lot.Id,
                ReferenceType = nameof(PurchaseLot),
                PurchaseLotId = lot.Id,
                QuantityBefore = (int)Math.Round(before),
                QuantityChange = (int)Math.Round(item.Quantity),
                QuantityAfter = (int)Math.Round(after),
                Reason = $"Purchase from {supplier.Name}" + (request.InvoiceNumber is null ? "" : $" (Inv# {request.InvoiceNumber})"),
                CreatedByUserId = _currentUserContext.UserId,
                OccurredAt = DateTime.UtcNow
            });

            responseItems.Add(new PurchaseLot_Create_ItemResponse
            {
                RawMaterialId = item.RawMaterialId,
                RawMaterialName = material.Name,
                Quantity = item.Quantity,
                Unit = item.Unit,
                LineAmount = item.LineAmount,
                BaseUnitCost = baseUnitCost,
                AllocatedTax = allocatedTax,
                AllocatedDelivery = allocatedDelivery,
                LandedUnitCost = landedUnitCost,
                StockBefore = before,
                StockAfter = after
            });
        }

        _context.InventoryLedger.AddRange(ledgerEntries);

        // Single SaveChangesAsync — PurchaseLot + all PurchaseLotItems + all ledger rows
        // commit together in one implicit transaction (EF Core's standard behaviour for a
        // single SaveChanges call), or none of them do.
        await _context.SaveChangesAsync(cancellationToken);

        return Result<PurchaseLot_Create_Response>.Success(new PurchaseLot_Create_Response
        {
            Id = lot.Id,
            SupplierName = supplier.Name,
            PurchaseDate = lot.PurchaseDate,
            InvoiceNumber = lot.InvoiceNumber,
            Subtotal = subtotal,
            TaxAmount = lot.TaxAmount,
            DeliveryCharge = lot.DeliveryCharge,
            TotalAmount = lot.TotalAmount,
            Items = responseItems
        });
    }
}
