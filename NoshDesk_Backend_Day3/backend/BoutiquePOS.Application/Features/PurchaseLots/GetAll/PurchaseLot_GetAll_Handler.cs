using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.PurchaseLots.GetAll;

public class PurchaseLot_GetAll_Handler
    : IRequestHandler<PurchaseLot_GetAll_Query, Result<List<PurchaseLot_GetAll_Response>>>
{
    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public PurchaseLot_GetAll_Handler(IAppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<Result<List<PurchaseLot_GetAll_Response>>> Handle(
        PurchaseLot_GetAll_Query request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        var lots = await _context.PurchaseLots
            .Include(l => l.Supplier)
            .Include(l => l.Items)
            .Where(l => l.TenantId == tenantId)
            .OrderByDescending(l => l.PurchaseDate)
            .Select(l => new PurchaseLot_GetAll_Response
            {
                Id = l.Id,
                SupplierName = l.Supplier.Name,
                PurchaseDate = l.PurchaseDate,
                InvoiceNumber = l.InvoiceNumber,
                TaxAmount = l.TaxAmount,
                DeliveryCharge = l.DeliveryCharge,
                TotalAmount = l.TotalAmount,
                PaidBy = l.PaidBy,
                LineCount = l.Items.Count
            })
            .ToListAsync(cancellationToken);

        return Result<List<PurchaseLot_GetAll_Response>>.Success(lots);
    }
}
