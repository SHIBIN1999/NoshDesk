namespace BoutiquePOS.Domain.Enums;

/// <summary>
/// NoshDesk role hierarchy (converted from the BoutiquePOS retail role model on
/// Day 1 of the NoshDesk conversion — see docs/NOSHDESK_ENTITY_MAPPING.md).
///
/// Historical mapping:
///   SuperAdmin     -> SuperAdmin   (unchanged — platform role)
///   BoutiqueOwner  -> Owner
///   StoreManager   -> Manager
///   Cashier        -> Salesperson
///   (new)          -> Board        (added — sits above Owner per NoshDesk RFP / Board Training)
///
/// This is a full-MVP role set for Day 1. Per the Day 1 spec we are NOT building the
/// custom/data-driven role engine yet (see docs/KNOWN_GAPS_AND_CLARIFICATIONS.md) —
/// the schema is deliberately kept simple (a single enum column on User) so that it
/// can be replaced by a data-driven role/permission table later without another
/// destructive migration of the User table itself.
/// </summary>
public enum UserRole
{
    SuperAdmin,
    Board,
    Owner,
    Manager,
    Salesperson
}
