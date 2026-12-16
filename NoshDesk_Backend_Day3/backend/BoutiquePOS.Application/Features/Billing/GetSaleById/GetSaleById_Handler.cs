using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.Billing.GetSaleById;

public class GetSaleById_Query : IRequest<Result<GetSaleById_Response>>
{
    public Guid SaleId { get; set; }
}

public class GetSaleById_ItemResponse
{
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineDiscountAmount { get; set; }
    public decimal TaxableAmount { get; set; }
    public decimal GstRate { get; set; }
    public decimal GstAmount { get; set; }
    public decimal LineTotal { get; set; }
}

public class GetSaleById_PaymentResponse
{
    public string PaymentMode { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string? ReferenceNumber { get; set; }
}

public class GetSaleById_Response
{
    public Guid SaleId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime InvoiceDate { get; set; }
    public string? CustomerReference { get; set; }
    public List<GetSaleById_ItemResponse> Items { get; set; } = new();
    public decimal SubTotal { get; set; }
    public decimal ItemDiscountTotal { get; set; }
    public decimal InvoiceDiscountAmount { get; set; }
    public decimal TaxableTotal { get; set; }
    public decimal GstTotal { get; set; }
    public decimal GrandTotal { get; set; }
    public List<GetSaleById_PaymentResponse> Payments { get; set; } = new();
}

public class GetSaleById_Handler : IRequestHandler<GetSaleById_Query, Result<GetSaleById_Response>>
{
    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public GetSaleById_Handler(IAppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<Result<GetSaleById_Response>> Handle(
        GetSaleById_Query request,
        CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        var sale = await _context.Sales
            .Include(s => s.Items).ThenInclude(i => i.ProductVariant).ThenInclude(v => v.Product)
            .Include(s => s.Invoice)
            .Include(s => s.Payment).ThenInclude(p => p!.Splits)
            .FirstOrDefaultAsync(s => s.Id == request.SaleId && s.TenantId == tenantId, cancellationToken);

        if (sale is null || sale.Invoice is null)
            return Result<GetSaleById_Response>.Failure("Sale not found.");

        return Result<GetSaleById_Response>.Success(new GetSaleById_Response
        {
            SaleId = sale.Id,
            InvoiceNumber = sale.Invoice.InvoiceNumber,
            InvoiceDate = sale.Invoice.InvoiceDate.ToDateTime(TimeOnly.MinValue),
            CustomerReference = sale.CustomerReference,
            Items = sale.Items.Select(i => new GetSaleById_ItemResponse
            {
                ProductName = i.ProductVariant.Product.Name,
                Sku = i.ProductVariant.Sku,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                LineDiscountAmount = i.LineDiscountAmount,
                TaxableAmount = i.TaxableAmount,
                GstRate = i.GstRate,
                GstAmount = i.GstAmount,
                LineTotal = i.LineTotal
            }).ToList(),
            SubTotal = sale.SubTotal,
            ItemDiscountTotal = sale.ItemDiscountTotal,
            InvoiceDiscountAmount = sale.InvoiceDiscountAmount,
            TaxableTotal = sale.TaxableTotal,
            GstTotal = sale.GstTotal,
            GrandTotal = sale.GrandTotal,
            Payments = sale.Payment?.Splits.Select(s => new GetSaleById_PaymentResponse
            {
                PaymentMode = s.PaymentMode.ToString(),
                Amount = s.Amount,
                ReferenceNumber = s.ReferenceNumber
            }).ToList() ?? new()
        });
    }
}
