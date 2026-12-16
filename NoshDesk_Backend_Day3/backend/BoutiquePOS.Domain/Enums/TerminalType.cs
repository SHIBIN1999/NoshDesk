namespace BoutiquePOS.Domain.Enums;

/// <summary>Type of selling channel / terminal in the NoshDesk "Central Warehouse + channels" model.</summary>
public enum TerminalType
{
    /// <summary>Central Warehouse — the default finished-goods stock location. Not itself a selling channel.</summary>
    CentralWarehouse,
    Online,
    PopUp,
    OwnStore,
    Partner,
    Aggregator
}
