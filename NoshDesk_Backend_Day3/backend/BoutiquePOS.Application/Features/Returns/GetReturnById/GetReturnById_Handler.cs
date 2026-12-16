using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Enums;
using BoutiquePOS.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.Returns.GetReturnById;

// ── Query ─────────────────────────────────────────────────────────────────────

public class GetReturnById_Query : IRequest<Result<GetReturnById_Response>>
{
    public Guid ReturnId { get; set; }
}

// ── Response shapes ───────────────────────────────────────────────────────────

public class ReturnItemDetail
{
    public Guid SaleReturnItemId { get; set; }
    public Guid ProductVariantId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string? Size { get; set; }
    public string? Color { get; set; }
    public int ReturnQuantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}

public class ExchangeDetail
{
    public Guid ExchangeTransactionId { get; set; }
    public Guid ReplacementProductVariantId { get; set; }
    public string ReplacementSku { get; set; } = string.Empty;
    public string ReplacementProductName { get; set; } = string.Empty;
    public int ReplacementQuantity { get; set; }
    public decimal ReplacementUnitPrice { get; set; }
    public decimal DifferenceAmount { get; set; }
}

public class RefundDetail
{
    public Guid RefundTransactionId { get; set; }
    public PaymentMode RefundMode { get; set; }
    public decimal RefundAmount { get; set; }
    public string? ReferenceNumber { get; set; }
    public DateTime RefundedAt { get; set; }
}

public class ReturnLedgerEntry
{
    public Guid ReturnLedgerId { get; set; }
    public Guid ProductVariantId { get; set; }
    public string Sku { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineRefundAmount { get; set; }
    public MovementType MovementType { get; set; }
    public Guid InventoryLedgerId { get; set; }
    public DateTime OccurredAt { get; set; }
}

public class GetReturnById_Response
{
    public Guid SaleReturnId { get; set; }
    public Guid OriginalSaleId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime ReturnDate { get; set; }
    public ReturnStatus Status { get; set; }
    public string ReturnReason { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public decimal TotalRefundableAmount { get; set; }
    public bool IsExchange { get; set; }

    public List<ReturnItemDetail> Items { get; set; } = new();
    public ExchangeDetail? Exchange { get; set; }
    public RefundDetail? Refund { get; set; }
    public List<ReturnLedgerEntry> LedgerEntries { get; set; } = new();
}

// ── Handler ───────────────────────────────────────────────────────────────────

public class GetReturnById_Handler : IRequestHandler<GetReturnById_Query, Result<GetReturnById_Response>>
{
    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public GetReturnById_Handler(IAppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<Result<GetReturnById_Response>> Handle(
        GetReturnById_Query request,
        CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        var ret = await _context.SaleReturns
            .Include(r => r.Items)
                .ThenInclude(i => i.OriginalSaleItem)
                    .ThenInclude(si => si.ProductVariant)
                        .ThenInclude(v => v.Product)
            .Include(r => r.OriginalSale)
                .ThenInclude(s => s.Invoice)
            .Include(r => r.ExchangeTransaction)
                .ThenInclude(e => e!.ReplacementProductVariant)
                    .ThenInclude(v => v.Product)
            .Include(r => r.RefundTransaction)
            .FirstOrDefaultAsync(r => r.Id == request.ReturnId && r.TenantId == tenantId, cancellationToken);

        if (ret is null)
            return Result<GetReturnById_Response>.Failure("Return not found.");

        // Load return ledger entries separately (avoid cartesian explosion)
        var ledgerEntries = await _context.ReturnLedger
            .Where(l => l.SaleReturnId == ret.Id && l.TenantId == tenantId)
            .Join(_context.ProductVariants, l => l.ProductVariantId, v => v.Id,
                (l, v) => new ReturnLedgerEntry
                {
                    ReturnLedgerId    = l.Id,
                    ProductVariantId  = l.ProductVariantId,
                    Sku               = v.Sku,
                    Quantity          = l.ReturnQuantity,
                    UnitPrice         = l.UnitPrice,
                    LineRefundAmount  = l.LineRefundAmount,
                    MovementType      = l.MovementType,
                    InventoryLedgerId = l.InventoryLedgerId,
                    OccurredAt        = l.OccurredAt
                })
            .ToListAsync(cancellationToken);

        ExchangeDetail? exchangeDetail = null;
        if (ret.ExchangeTransaction is { } ex)
        {
            exchangeDetail = new ExchangeDetail
            {
                ExchangeTransactionId       = ex.Id,
                ReplacementProductVariantId = ex.ReplacementProductVariantId,
                ReplacementSku              = ex.ReplacementProductVariant.Sku,
                ReplacementProductName      = ex.ReplacementProductVariant.Product.Name,
                ReplacementQuantity         = ex.ReplacementQuantity,
                ReplacementUnitPrice        = ex.ReplacementUnitPrice,
                DifferenceAmount            = ex.DifferenceAmount
            };
        }

        RefundDetail? refundDetail = null;
        if (ret.RefundTransaction is { } rf)
        {
            refundDetail = new RefundDetail
            {
                RefundTransactionId = rf.Id,
                RefundMode          = rf.RefundMode,
                RefundAmount        = rf.RefundAmount,
                ReferenceNumber     = rf.ReferenceNumber,
                RefundedAt          = rf.RefundedAt
            };
        }

        return Result<GetReturnById_Response>.Success(new GetReturnById_Response
        {
            SaleReturnId          = ret.Id,
            OriginalSaleId        = ret.OriginalSaleId,
            InvoiceNumber         = ret.OriginalSale.Invoice?.InvoiceNumber ?? string.Empty,
            ReturnDate            = ret.ReturnDate,
            Status                = ret.Status,
            ReturnReason          = ret.ReturnReason,
            Notes                 = ret.Notes,
            TotalRefundableAmount = ret.TotalRefundableAmount,
            IsExchange            = ret.ExchangeTransaction is not null,
            Items = ret.Items.Select(i => new ReturnItemDetail
            {
                SaleReturnItemId = i.Id,
                ProductVariantId = i.ProductVariantId,
                ProductName      = i.OriginalSaleItem.ProductVariant.Product.Name,
                Sku              = i.OriginalSaleItem.ProductVariant.Sku,
                Size             = i.OriginalSaleItem.ProductVariant.Size,
                Color            = i.OriginalSaleItem.ProductVariant.Color,
                ReturnQuantity   = i.ReturnQuantity,
                UnitPrice        = i.UnitPrice,
                LineTotal        = i.LineTotal
            }).ToList(),
            Exchange       = exchangeDetail,
            Refund         = refundDetail,
            LedgerEntries  = ledgerEntries
        });
    }
}
