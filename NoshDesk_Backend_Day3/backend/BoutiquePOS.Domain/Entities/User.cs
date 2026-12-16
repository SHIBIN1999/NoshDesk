using BoutiquePOS.Domain.Common;
using BoutiquePOS.Domain.Enums;
using BoutiquePOS.Domain.Entities.Terminals;

namespace BoutiquePOS.Domain.Entities;

/// <summary>
/// NoshDesk team member. Converted from the BoutiquePOS User (Day 1) to the
/// Board/Owner/Manager/Salesperson hierarchy — see docs/NOSHDESK_ENTITY_MAPPING.md.
/// JWT/email+password login is retained unchanged for this MVP; PinHash is added so a
/// PIN-based POS/terminal-authorisation flow (Manager override, terminal login) can be
/// layered on later without another destructive migration of this table.
/// </summary>
public class User : BaseEntity
{
    public Guid TenantId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Salesperson;
    public bool IsActive { get; set; } = true;

    // ── NoshDesk Day 1 additions ────────────────────────────────────────────
    /// <summary>Hashed 4-6 digit PIN for fast POS/terminal login and Manager-override authorisation.
    /// Nullable — not every seeded user has a PIN set on Day 1; full PIN-login flow is Day 3.</summary>
    public string? PinHash { get; set; }

    /// <summary>Optional home/primary terminal this user is expected to operate from.</summary>
    public Guid? PrimaryTerminalId { get; set; }
    public Terminal? PrimaryTerminal { get; set; }
}
