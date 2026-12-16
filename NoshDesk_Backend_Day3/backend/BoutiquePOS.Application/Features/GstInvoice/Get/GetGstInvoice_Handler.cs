using BoutiquePOS.Application.Common;
using BoutiquePOS.Application.Common.Gst;
using BoutiquePOS.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.GstInvoice.Get;

public class GetGstInvoice_Query : IRequest<Result<GetGstInvoice_Response>>
{
    public Guid SaleId { get; set; }
}

public class GstInvoiceLineItem
{
    public string  ProductName        { get; set; } = string.Empty;
    public string  Sku                { get; set; } = string.Empty;
    public string  HsnCode            { get; set; } = string.Empty;
    public int     Quantity           { get; set; }
    public decimal UnitPrice          { get; set; }
    public decimal LineDiscountAmount { get; set; }
    public decimal TaxableAmount      { get; set; }
    public decimal GstRatePercent     { get; set; }
    public decimal CgstRate           { get; set; }
    public decimal CgstAmount         { get; set; }
    public decimal SgstRate           { get; set; }
    public decimal SgstAmount         { get; set; }
    public decimal IgstRate           { get; set; }
    public decimal IgstAmount         { get; set; }
    public decimal LineTotal          { get; set; }
}

public class GstPaymentLine
{
    public string  PaymentMode { get; set; } = string.Empty;
    public decimal Amount      { get; set; }
}

public class GetGstInvoice_Response
{
    public Guid     SaleId               { get; set; }
    public string   InvoiceNumber        { get; set; } = string.Empty;
    public string   InvoiceDate          { get; set; } = string.Empty;
    public string   GstType              { get; set; } = string.Empty;
    public string   SupplierGstin        { get; set; } = string.Empty;
    public string   LegalBusinessName    { get; set; } = string.Empty;
    public string?  CustomerName         { get; set; }
    public List<GstInvoiceLineItem> Items { get; set; } = new();
    public decimal  SubTotal             { get; set; }
    public decimal  ItemDiscountTotal    { get; set; }
    public decimal  InvoiceDiscountAmount { get; set; }
    public decimal  TaxableTotal         { get; set; }
    public decimal  TotalCgst            { get; set; }
    public decimal  TotalSgst            { get; set; }
    public decimal  TotalIgst            { get; set; }
    public decimal  TotalGst             { get; set; }
    public decimal  GrandTotal           { get; set; }
    public List<GstPaymentLine> Payments { get; set; } = new();
}

public class GetGstInvoice_Handler
    : IRequestHandler<GetGstInvoice_Query, Result<GetGstInvoice_Response>>
{
    private readonly IAppDbContext  _db;
    private readonly ITenantContext _tenant;

    public GetGstInvoice_Handler(IAppDbContext db, ITenantContext tenant)
    {
        _db = db; _tenant = tenant;
    }

    public async Task<Result<GetGstInvoice_Response>> Handle(
        GetGstInvoice_Query query, CancellationToken cancellationToken)
    {
        var tenantId = _tenant.TenantId;

        var sale = await _db.Sales
            .Include(s => s.Items)
                .ThenInclude(i => i.ProductVariant)
                    .ThenInclude(v => v.Product)
            .Include(s => s.Payment)
                .ThenInclude(p => p!.Splits)
            .Include(s => s.Invoice)
            .Include(s => s.Customer)
            .FirstOrDefaultAsync(
                s => s.Id == query.SaleId && s.TenantId == tenantId,
                cancellationToken);

        if (sale is null)
            return Result<GetGstInvoice_Response>.Failure("Sale not found.");

        if (sale.Invoice is null)
            return Result<GetGstInvoice_Response>.Failure("Invoice not generated for this sale.");

        var gstConfig = await _db.GstConfigurations
            .FirstOrDefaultAsync(
                g => g.TenantId == tenantId && g.IsActive,
                cancellationToken);

        if (gstConfig is null)
            return Result<GetGstInvoice_Response>.Failure(
                "GST configuration not set up. Please configure GST settings first.");

        // HSN code source: read directly from Product.HsnCode (set on the Product
        // edit screen). Previously this looked up ProductTaxMapping, a separate
        // table with no UI anywhere to populate it — every invoice showed a blank
        // HSN code as a result, regardless of what was set on the product. Product
        // Bible §13 requires HSN codes on GST invoices, so this reads the field
        // that's actually editable and actually populated.
        var lineItems = new List<GstInvoiceLineItem>();

        foreach (var item in sale.Items)
        {
            var gstResult = GstCalculator.Calculate(
                item.TaxableAmount,
                item.GstRate,
                gstConfig.DefaultGstType);

            lineItems.Add(new GstInvoiceLineItem
            {
                ProductName        = item.ProductVariant?.Product?.Name ?? "Unknown",
                Sku                = item.ProductVariant?.Sku ?? string.Empty,
                HsnCode            = item.ProductVariant?.Product?.HsnCode ?? string.Empty,
                Quantity           = item.Quantity,
                UnitPrice          = item.UnitPrice,
                LineDiscountAmount = item.LineDiscountAmount,
                TaxableAmount      = item.TaxableAmount,
                GstRatePercent     = item.GstRate,
                CgstRate           = gstResult.CgstRate,
                CgstAmount         = gstResult.CgstAmount,
                SgstRate           = gstResult.SgstRate,
                SgstAmount         = gstResult.SgstAmount,
                IgstRate           = gstResult.IgstRate,
                IgstAmount         = gstResult.IgstAmount,
                LineTotal          = item.LineTotal,
            });
        }

        var payments = sale.Payment?.Splits
            .Select(ps => new GstPaymentLine
            {
                PaymentMode = ps.PaymentMode.ToString(),
                Amount      = ps.Amount,
            }).ToList() ?? new List<GstPaymentLine>();

        var totalCgst = lineItems.Sum(l => l.CgstAmount);
        var totalSgst = lineItems.Sum(l => l.SgstAmount);
        var totalIgst = lineItems.Sum(l => l.IgstAmount);

        return Result<GetGstInvoice_Response>.Success(new GetGstInvoice_Response
        {
            SaleId                = sale.Id,
            InvoiceNumber         = sale.Invoice.InvoiceNumber,
            InvoiceDate           = sale.CreatedAt.ToString("yyyy-MM-ddTHH:mm:ssZ"),
            GstType               = gstConfig.DefaultGstType.ToString(),
            SupplierGstin         = gstConfig.GstRegistrationNumber,
            LegalBusinessName     = gstConfig.LegalBusinessName,
            CustomerName          = sale.Customer?.Name,
            Items                 = lineItems,
            SubTotal              = sale.SubTotal,
            ItemDiscountTotal     = sale.ItemDiscountTotal,
            InvoiceDiscountAmount = sale.InvoiceDiscountAmount,
            TaxableTotal          = sale.TaxableTotal,
            TotalCgst             = Math.Round(totalCgst, 2),
            TotalSgst             = Math.Round(totalSgst, 2),
            TotalIgst             = Math.Round(totalIgst, 2),
            TotalGst              = Math.Round(totalCgst + totalSgst + totalIgst, 2),
            GrandTotal            = sale.GrandTotal,
            Payments              = payments,
        });
    }
}
