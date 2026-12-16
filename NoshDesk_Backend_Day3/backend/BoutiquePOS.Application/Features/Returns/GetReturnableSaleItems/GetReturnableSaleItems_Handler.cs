using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Entities.Billing;
using BoutiquePOS.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.Returns.GetReturnableSaleItems;

// ── Query + Response ──────────────────────────────────────────────────────────

public class GetReturnableSaleItems_Query : IRequest<Result<GetReturnableSaleItems_Response>>
{
    public Guid SaleId { get; set; }
    public string? InvoiceNumber { get; set; }
}

public class ReturnableItem
{
    public Guid SaleItemId { get; set; }
    public Guid ProductVariantId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string? Size { get; set; }
    public string? Color { get; set; }
    public int SoldQuantity { get; set; }
    public int AlreadyReturnedQuantity { get; set; }
    public int ReturnableQuantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal MaxRefundableAmount { get; set; }
}

public class GetReturnableSaleItems_Response
{
    public Guid SaleId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime SaleDate { get; set; }
    public string? CustomerName { get; set; }
    public decimal OriginalTotal { get; set; }
    public List<ReturnableItem> Items { get; set; } = new();
    public decimal MaxTotalRefundable { get; set; }
}

// ── Handler ───────────────────────────────────────────────────────────────────

public class GetReturnableSaleItems_Handler
    : IRequestHandler<GetReturnableSaleItems_Query, Result<GetReturnableSaleItems_Response>>
{
    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public GetReturnableSaleItems_Handler(IAppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<Result<GetReturnableSaleItems_Response>> Handle(
        GetReturnableSaleItems_Query request,
        CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        // 1. Resolve the sale — by InvoiceNumber if provided, otherwise by SaleId
        Sale? sale;

        if (!string.IsNullOrEmpty(request.InvoiceNumber))
        {
            var invoice = await _context.Invoices
                .FirstOrDefaultAsync(
                    i => i.InvoiceNumber == request.InvoiceNumber && i.TenantId == tenantId,
                    cancellationToken);

            if (invoice is null)
                return Result<GetReturnableSaleItems_Response>.Failure(
                    $"Invoice '{request.InvoiceNumber}' not found.");

            sale = await _context.Sales
                .Include(s => s.Items)
                    .ThenInclude(i => i.ProductVariant)
                        .ThenInclude(v => v.Product)
                .Include(s => s.Invoice)
                .Include(s => s.Customer)
                .FirstOrDefaultAsync(
                    s => s.Id == invoice.SaleId && s.TenantId == tenantId,
                    cancellationToken);
        }
        else
        {
            sale = await _context.Sales
                .Include(s => s.Items)
                    .ThenInclude(i => i.ProductVariant)
                        .ThenInclude(v => v.Product)
                .Include(s => s.Invoice)
                .Include(s => s.Customer)
                .FirstOrDefaultAsync(
                    s => s.Id == request.SaleId && s.TenantId == tenantId,
                    cancellationToken);
        }

        if (sale is null)
            return Result<GetReturnableSaleItems_Response>.Failure("Sale not found.");

        // 2. Load previously returned quantities for items in this sale
        var saleItemIds = sale.Items.Select(i => i.Id).ToList();

        var alreadyReturnedMap = await _context.SaleReturnItems
            .Where(ri => ri.TenantId == tenantId && saleItemIds.Contains(ri.OriginalSaleItemId))
            .GroupBy(ri => ri.OriginalSaleItemId)
            .Select(g => new { SaleItemId = g.Key, TotalReturned = g.Sum(ri => ri.ReturnQuantity) })
            .ToDictionaryAsync(x => x.SaleItemId, x => x.TotalReturned, cancellationToken);

        // 3. Build returnable item list (only include items with quantity still returnable)
        // NoshDesk Day 3: SaleItem.ProductVariantId is now nullable (NoshDesk sale lines
        // reference Product instead) — this Returns module is boutique-variant-specific, so
        // NoshDesk sale lines are filtered out here rather than crashing on a null variant.
        var returnableItems = sale.Items
            .Where(i => i.ProductVariantId != null)
            .Select(i =>
            {
                var alreadyReturned  = alreadyReturnedMap.GetValueOrDefault(i.Id, 0);
                var returnableQty    = i.Quantity - alreadyReturned;
                return new ReturnableItem
                {
                    SaleItemId              = i.Id,
                    ProductVariantId        = i.ProductVariantId!.Value,
                    ProductName             = i.ProductVariant.Product.Name,
                    Sku                     = i.ProductVariant.Sku,
                    Size                    = i.ProductVariant.Size,
                    Color                   = i.ProductVariant.Color,
                    SoldQuantity            = i.Quantity,
                    AlreadyReturnedQuantity = alreadyReturned,
                    ReturnableQuantity      = returnableQty,
                    UnitPrice               = i.UnitPrice,
                    MaxRefundableAmount     = returnableQty * i.UnitPrice
                };
            })
            .Where(ri => ri.ReturnableQuantity > 0)   // exclude fully-returned items
            .ToList();

        return Result<GetReturnableSaleItems_Response>.Success(new GetReturnableSaleItems_Response
        {
            SaleId              = sale.Id,
            InvoiceNumber       = sale.Invoice?.InvoiceNumber ?? string.Empty,
            SaleDate            = sale.CreatedAt,
            CustomerName        = sale.Customer?.Name,
            OriginalTotal       = sale.GrandTotal,
            Items               = returnableItems,
            MaxTotalRefundable  = returnableItems.Sum(i => i.MaxRefundableAmount)
        });
    }
}
