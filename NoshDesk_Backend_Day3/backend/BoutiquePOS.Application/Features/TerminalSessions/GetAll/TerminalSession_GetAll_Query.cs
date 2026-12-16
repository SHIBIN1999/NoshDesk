using BoutiquePOS.Application.Common;
using MediatR;

namespace BoutiquePOS.Application.Features.TerminalSessions.GetAll;

/// <summary>Lists terminal sessions. currentOnly=true (default) returns only sessions still
/// Open — this is what POS uses to check "has this terminal's day been opened?" before
/// allowing a sale (spec §5: "POS should clearly indicate that the selling day has not started").</summary>
public class TerminalSession_GetAll_Query : IRequest<Result<List<TerminalSession_GetAll_Response>>>
{
    public Guid? TerminalId { get; set; }
    public bool CurrentOnly { get; set; } = true;
}

public class TerminalSession_GetAll_Response
{
    public Guid Id { get; set; }
    public Guid TerminalId { get; set; }
    public string TerminalName { get; set; } = string.Empty;
    public DateOnly BusinessDate { get; set; }
    public string OpenedByName { get; set; } = string.Empty;
    public decimal OpeningFloat { get; set; }
    public DateTime OpenedAt { get; set; }
    public decimal CashIn { get; set; }
    public decimal CashOut { get; set; }
    public decimal Withdrawals { get; set; }
    public decimal ExpectedCash { get; set; }
    public decimal? CountedCash { get; set; }
    public decimal? Difference { get; set; }
    public DateTime? ClosedAt { get; set; }
    public string Status { get; set; } = string.Empty;
}
