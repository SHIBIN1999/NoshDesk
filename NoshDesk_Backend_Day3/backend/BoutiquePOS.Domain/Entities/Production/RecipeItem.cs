using BoutiquePOS.Domain.Common;

namespace BoutiquePOS.Domain.Entities.Production;

public class RecipeItem : TenantAwareEntity
{
    public Guid RecipeId { get; set; }
    public Recipe Recipe { get; set; } = null!;

    public Guid RawMaterialId { get; set; }
    public RawMaterial RawMaterial { get; set; } = null!;

    public decimal QuantityRequired { get; set; }

    /// <summary>Unit this quantity is expressed in — should match RawMaterial.Unit but stored
    /// explicitly so historical recipe lines remain readable even if a material's base unit
    /// is later changed.</summary>
    public string Unit { get; set; } = string.Empty;
}
