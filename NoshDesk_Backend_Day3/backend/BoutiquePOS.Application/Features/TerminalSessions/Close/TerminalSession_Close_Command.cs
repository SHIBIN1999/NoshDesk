using BoutiquePOS.Application.Common;
using MediatR;

namespace BoutiquePOS.Application.Features.TerminalSessions.Close;

/// <summary>NoshDesk Day 3 — "Close & Reconcile" (spec §12).
/// ExpectedCash = OpeningFloat + CashIn (cash sales) - CashOut - Withdrawals.
/// CashIn/CashOut/Withdrawals are tracked as they occur (cash sales increment CashIn via
/// the NoshDesk sale handler); this command only needs the counted amount and, if it
/// differs from expected, a mandatory note.</summary>
public class TerminalSession_Close_Command : IRequest<Result<TerminalSession_Close_Response>>
{
    public Guid TerminalSessionId { get; set; }
    public decimal CountedCash { get; set; }
    public string? ClosingNote { get; set; }
}

public class TerminalSession_Close_Response
{
    public Guid Id { get; set; }
    public decimal OpeningFloat { get; set; }
    public decimal CashIn { get; set; }
    public decimal CashOut { get; set; }
    public decimal Withdrawals { get; set; }
    public decimal ExpectedCash { get; set; }
    public decimal CountedCash { get; set; }
    public decimal Difference { get; set; }
    public DateTime ClosedAt { get; set; }
    public string Status { get; set; } = string.Empty;
}
