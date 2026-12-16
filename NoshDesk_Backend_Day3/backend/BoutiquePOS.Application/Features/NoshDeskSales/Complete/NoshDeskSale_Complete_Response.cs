namespace BoutiquePOS.Application.Features.NoshDeskSales.Complete;

public class NoshDeskSale_Complete_Response
{
    public Guid SaleId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime InvoiceDate { get; set; }
    public string TerminalName { get; set; } = string.Empty;
    public string SaleMode { get; set; } = string.Empty;
    public List<NoshDeskSaleItemResponse> Items { get; set; } = new();
    public decimal SubTotal { get; set; }
    public decimal ItemDiscountTotal { get; set; }
    public decimal DeliveryCharge { get; set; }
    public decimal ExtraCharge { get; set; }
    public decimal GrandTotal { get; set; }
    public decimal AmountPaid { get; set; }
    public decimal AmountOutstanding { get; set; }
    public DateTime? CreditDueDate { get; set; }
}

public class NoshDeskSaleItemResponse
{
    public string ProductName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineDiscountAmount { get; set; }
    public decimal LineTotal { get; set; }
    public bool IsGift { get; set; }
    public bool IsSample { get; set; }
    public decimal? CostSnapshot { get; set; }
}
