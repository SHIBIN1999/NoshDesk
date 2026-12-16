using BoutiquePOS.Domain.Enums;

namespace BoutiquePOS.Application.Features.Inventory.GetInventoryLedger;

public class GetInventoryLedger_Response
{
    public Guid LedgerId { get; set; }

    // NoshDesk Day 2 fix: this ledger now carries three different kinds of "what moved" —
    // a boutique ProductVariant, a NoshDesk Product, or a NoshDesk RawMaterial — so exactly
    // one of these three Id fields is set per row, and ItemName/ItemType tell the UI which.
    // ProductVariantId/Sku are kept nullable (previously required) rather than renamed, so
    // any existing boutique-variant-only caller of this response shape still compiles.
    public Guid? ProductVariantId { get; set; }
    public string? Sku { get; set; }
    public Guid? ProductId { get; set; }
    public Guid? RawMaterialId { get; set; }

    /// <summary>Display name of whichever item moved — the ProductVariant's product name,
    /// the NoshDesk Product's name, or the RawMaterial's name.</summary>
    public string ProductName { get; set; } = string.Empty;

    /// <summary>"ProductVariant" | "Product" | "RawMaterial" — tells the UI which of the
    /// three Id fields above is meaningful for this row.</summary>
    public string ItemType { get; set; } = string.Empty;

    public Guid? TerminalId { get; set; }
    public string? TerminalName { get; set; }

    public MovementType MovementType { get; set; }
    public Guid ReferenceId { get; set; }
    public int QuantityBefore { get; set; }
    public int QuantityChange { get; set; }
    public int QuantityAfter { get; set; }
    public string Reason { get; set; } = string.Empty;
    public DateTime OccurredAt { get; set; }
}
