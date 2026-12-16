using BoutiquePOS.Domain.Common;
using BoutiquePOS.Domain.Enums;

namespace BoutiquePOS.Domain.Entities.Terminals;

/// <summary>
/// A selling channel/location in the NoshDesk "Central Warehouse + selling channels" model
/// (Day 1 spec section 4). Central Warehouse itself is represented as a Terminal row with
/// Type = CentralWarehouse and is treated as the default finished-goods stock location —
/// it is seeded once per tenant and should not be deleted.
/// </summary>
public class Terminal : TenantAwareEntity
{
    public string Name { get; set; } = string.Empty;
    public TerminalType Type { get; set; } = TerminalType.OwnStore;

    /// <summary>Physical location, or partner/aggregator name depending on Type.</summary>
    public string? Location { get; set; }
    public string? PartnerName { get; set; }

    /// <summary>Used for PopUp-type terminals (e.g. a weekend bazaar stall).</summary>
    public DateTime? EventStartDate { get; set; }
    public DateTime? EventEndDate { get; set; }

    public bool IsActive { get; set; } = true;
}
