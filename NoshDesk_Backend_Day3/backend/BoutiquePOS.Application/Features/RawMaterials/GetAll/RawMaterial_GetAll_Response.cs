namespace BoutiquePOS.Application.Features.RawMaterials.GetAll;

public class RawMaterial_GetAll_Response
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal ReorderLevel { get; set; }

    /// <summary>Sum of QuantityRemaining across all PurchaseLotItems for this material —
    /// never a separately editable number (see RawMaterial.cs doc comment).</summary>
    public decimal CurrentStock { get; set; }
    public bool IsLowStock { get; set; }

    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }

    // ── NoshDesk Day 2 additions ────────────────────────────────────────────
    /// <summary>LandedUnitCost of the most recently purchased lot for this material (by
    /// PurchaseDate). Null if never purchased.</summary>
    public decimal? LatestLandedCost { get; set; }
    public DateTime? LastPurchaseDate { get; set; }
}
