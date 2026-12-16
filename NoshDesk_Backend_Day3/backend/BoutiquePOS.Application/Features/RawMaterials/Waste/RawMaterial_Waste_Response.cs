namespace BoutiquePOS.Application.Features.RawMaterials.Waste;

public class RawMaterial_Waste_Response
{
    public Guid RawMaterialId { get; set; }
    public decimal QuantityWasted { get; set; }
    public decimal StockBefore { get; set; }
    public decimal StockAfter { get; set; }
    public int LotsAffected { get; set; }
}
