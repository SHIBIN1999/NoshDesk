namespace BoutiquePOS.Application.Features.PurchaseLots.Create;

public class PurchaseLot_Create_Response
{
    public Guid Id { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public DateTime PurchaseDate { get; set; }
    public string? InvoiceNumber { get; set; }
    public decimal Subtotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal DeliveryCharge { get; set; }
    public decimal TotalAmount { get; set; }
    public List<PurchaseLot_Create_ItemResponse> Items { get; set; } = new();
}

public class PurchaseLot_Create_ItemResponse
{
    public Guid RawMaterialId { get; set; }
    public string RawMaterialName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public decimal LineAmount { get; set; }
    public decimal BaseUnitCost { get; set; }
    public decimal AllocatedTax { get; set; }
    public decimal AllocatedDelivery { get; set; }
    public decimal LandedUnitCost { get; set; }
    public decimal StockBefore { get; set; }
    public decimal StockAfter { get; set; }
}
