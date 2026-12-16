namespace BoutiquePOS.Application.Features.Inventory.GetLowStock;

public class GetLowStock_Response
{
    public Guid ProductVariantId { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string? Size { get; set; }
    public string? Color { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int QuantityOnHand { get; set; }
    public int ThresholdQuantity { get; set; }
    public int Shortfall { get; set; }
}
