namespace BoutiquePOS.Application.Features.PurchaseLots.GetAll;

public class PurchaseLot_GetAll_Response
{
    public Guid Id { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public DateTime PurchaseDate { get; set; }
    public string? InvoiceNumber { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal DeliveryCharge { get; set; }
    public decimal TotalAmount { get; set; }
    public string? PaidBy { get; set; }
    public int LineCount { get; set; }
}
