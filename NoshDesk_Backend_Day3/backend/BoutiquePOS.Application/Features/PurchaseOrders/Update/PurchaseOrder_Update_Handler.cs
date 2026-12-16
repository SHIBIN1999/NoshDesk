using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Entities.Purchasing;
using BoutiquePOS.Domain.Enums;
using BoutiquePOS.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.PurchaseOrders.Update;

public class PurchaseOrder_Update_Handler
    : IRequestHandler<PurchaseOrder_Update_Command, Result<PurchaseOrder_Update_Response>>
{
    private readonly IAppDbContext _db;
    private readonly ITenantContext _tenant;
    private readonly IAuditLogService _audit;

    public PurchaseOrder_Update_Handler(IAppDbContext db, ITenantContext tenant, IAuditLogService audit)
    {
        _db = db; _tenant = tenant; _audit = audit;
    }

    public async Task<Result<PurchaseOrder_Update_Response>> Handle(
        PurchaseOrder_Update_Command request, CancellationToken cancellationToken)
    {
        var tenantId = _tenant.TenantId;

        var po = await _db.PurchaseOrders
            .Include(p => p.LineItems)
            .FirstOrDefaultAsync(p => p.Id == request.PurchaseOrderId && p.TenantId == tenantId, cancellationToken);

        if (po is null)
            return Result<PurchaseOrder_Update_Response>.Failure("Purchase order not found.");

        if (po.Status != PurchaseOrderStatus.Draft)
            return Result<PurchaseOrder_Update_Response>.Failure("Only draft purchase orders can be edited.");

        var supplierExists = await _db.Suppliers
            .AnyAsync(s => s.Id == request.SupplierId && s.TenantId == tenantId && s.IsActive, cancellationToken);

        if (!supplierExists)
            return Result<PurchaseOrder_Update_Response>.Failure("Supplier not found or is inactive for this tenant.");

        var variantIds = request.LineItems.Select(l => l.ProductVariantId).Distinct().ToList();
        var validVariantCount = await _db.ProductVariants
            .Include(v => v.Product)
            .CountAsync(v => variantIds.Contains(v.Id) && v.Product.TenantId == tenantId, cancellationToken);

        if (validVariantCount != variantIds.Count)
            return Result<PurchaseOrder_Update_Response>.Failure("One or more product variants were not found for this tenant.");

        po.SupplierId = request.SupplierId;
        po.OrderDate = request.OrderDate;
        po.ExpectedDeliveryDate = request.ExpectedDeliveryDate;
        po.Remarks = request.Remarks?.Trim();
        po.UpdatedAt = DateTime.UtcNow;

        // Fixed alongside the identical bug in Recipe_Upsert_Handler (NoshDesk Day 2):
        // only .Clear() the navigation collection — do not also call
        // _db.PurchaseOrderLineItems.Remove() on the same tracked entities. Doing both
        // marks the same rows for deletion two different ways in one SaveChanges call,
        // which throws DbUpdateConcurrencyException ("expected to affect 1 row(s), but
        // actually affected 0 row(s)") since PurchaseOrderLineItem.PurchaseOrderId is a
        // required FK and EF Core already auto-deletes orphaned required children.
        po.LineItems.Clear();

        foreach (var line in request.LineItems)
        {
            // NoshDesk Day 2 fix (same root cause as Recipe_Upsert_Handler): every new
            // PurchaseOrderLineItem already has a real, non-default Id the moment it's
            // constructed (BaseEntity.Id = Guid.NewGuid()). Adding it ONLY via
            // po.LineItems.Add(...) on an already-loaded (Unchanged) parent lets EF Core
            // mistake it for an existing row being re-attached rather than a new one,
            // generating an UPDATE that matches 0 rows instead of an INSERT. Explicitly
            // adding to the DbSet forces the correct Added state regardless of the parent's
            // own tracking state.
            var lineItem = new PurchaseOrderLineItem
            {
                TenantId = tenantId,
                PurchaseOrderId = po.Id,
                ProductVariantId = line.ProductVariantId,
                OrderedQuantity = line.OrderedQuantity,
                ExpectedCostPrice = line.ExpectedCostPrice,
                ExpectedDeliveryDate = line.ExpectedDeliveryDate,
                LineTotal = line.OrderedQuantity * line.ExpectedCostPrice,
                CreatedAt = DateTime.UtcNow,
            };
            po.LineItems.Add(lineItem);
            _db.PurchaseOrderLineItems.Add(lineItem);
        }

        po.TotalExpectedCost = po.LineItems.Sum(l => l.LineTotal);

        await _db.SaveChangesAsync(cancellationToken);

        await _audit.LogAsync(
            AuditAction.PurchaseOrderUpdated,
            nameof(PurchaseOrder),
            $"Purchase order {po.PoNumber} updated — {po.LineItems.Count} line item(s), total expected cost ₹{po.TotalExpectedCost}.",
            po.Id,
            cancellationToken);

        return Result<PurchaseOrder_Update_Response>.Success(new PurchaseOrder_Update_Response
        {
            PurchaseOrderId = po.Id,
            PoNumber = po.PoNumber,
            SupplierId = po.SupplierId,
            Status = po.Status,
            OrderDate = po.OrderDate,
            ExpectedDeliveryDate = po.ExpectedDeliveryDate,
            TotalExpectedCost = po.TotalExpectedCost,
            LineItemCount = po.LineItems.Count,
            UpdatedAt = po.UpdatedAt,
        });
    }
}
