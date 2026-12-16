using BoutiquePOS.Domain.Common;
using BoutiquePOS.Domain.Entities.Terminals;
using BoutiquePOS.Domain.Enums;

namespace BoutiquePOS.Domain.Entities.Finance;

/// <summary>
/// One open->close cash session at a Terminal for a business date. Full cash-denomination
/// counting and the open/close POS workflow are Day 3 (see Day 1 spec, "Explicitly NOT
/// Required on Day 1" — cash denomination counter). This entity exists on Day 1 purely as
/// the schema foundation.
///
/// ExpectedCash formula (Key Business Rule): OpeningFloat + CashIn (cash sales) - CashOut -
/// Withdrawals. Difference = CountedCash - ExpectedCash, and a discrepancy requires a note.
/// </summary>
public class TerminalSession : TenantAwareEntity
{
    public Guid TerminalId { get; set; }
    public Terminal Terminal { get; set; } = null!;

    public DateOnly BusinessDate { get; set; }

    public Guid OpenedByUserId { get; set; }
    public decimal OpeningFloat { get; set; }
    public DateTime OpenedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ClosedAt { get; set; }

    public decimal CashIn { get; set; }
    public decimal CashOut { get; set; }
    public decimal Withdrawals { get; set; }

    public decimal ExpectedCash { get; set; }
    public decimal? CountedCash { get; set; }
    public decimal? Difference { get; set; }

    public string? ClosingNote { get; set; }

    public TerminalSessionStatus Status { get; set; } = TerminalSessionStatus.Open;
}
