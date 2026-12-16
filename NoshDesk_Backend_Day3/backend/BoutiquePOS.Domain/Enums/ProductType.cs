namespace BoutiquePOS.Domain.Enums;

/// <summary>How a NoshDesk Product is produced/sourced. Drives recipe/costing behaviour.</summary>
public enum ProductType
{
    /// <summary>Bought-and-sold-as-is item with a manually entered cost (no recipe).</summary>
    Standard,

    /// <summary>Made in-house from a Recipe/BOM of raw materials, produced in ProductionBatches.</summary>
    FreshlyMade,

    /// <summary>A raw-material-like item that is also directly sellable (e.g. loose packaging, add-ons).</summary>
    SupplyItem
}
