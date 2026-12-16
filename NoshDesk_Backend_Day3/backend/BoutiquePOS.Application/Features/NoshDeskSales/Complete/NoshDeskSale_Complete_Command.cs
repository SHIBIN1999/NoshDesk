using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Enums;
using MediatR;

namespace BoutiquePOS.Application.Features.NoshDeskSales.Complete;

/// <summary>
/// NoshDesk Day 3 — the NoshDesk POS "Charge" action (spec §6-9). A parallel sale path to
/// the boutique CompleteSale_Handler: same entities (Sale, SaleItem, Payment, PaymentSplit,
/// Invoice), same atomic-single-SaveChanges discipline, but sells NoshDesk Products from
/// Terminal/Batch stock instead of ProductVariant/InventoryStock, and adds Gift/Sample and
/// Credit handling. The boutique sale path is untouched by this feature.
/// </summary>
public class NoshDeskSale_Complete_Command : IRequest<Result<NoshDeskSale_Complete_Response>>
{
    public Guid TerminalId { get; set; }
    public List<NoshDeskSaleLineInput> Items { get; set; } = new();

    public SaleMode SaleMode { get; set; } = SaleMode.PaidNow;

    /// <summary>Free-text "Name / Phone" — stored on Sale.CustomerReference. Required for Credit.</summary>
    public string? CustomerReference { get; set; }
    public int? CreditDays { get; set; }

    public decimal DeliveryCharge { get; set; }
    public decimal ExtraCharge { get; set; }

    /// <summary>Required (and must reconcile to the grand total) when SaleMode is PaidNow.
    /// Must be empty when SaleMode is Credit.</summary>
    public List<NoshDeskSalePaymentInput> Payments { get; set; } = new();
}

public class NoshDeskSaleLineInput
{
    public Guid ProductId { get; set; }
    public decimal Quantity { get; set; }
    public decimal LineDiscountAmount { get; set; }
    public bool IsGift { get; set; }
    public bool IsSample { get; set; }
}

public class NoshDeskSalePaymentInput
{
    public PaymentMode PaymentMode { get; set; }
    public decimal Amount { get; set; }
    public string? ReferenceNumber { get; set; }
}
