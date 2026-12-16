using BoutiquePOS.Application.Common;
using MediatR;

namespace BoutiquePOS.Application.Features.TerminalSessions.Open;

/// <summary>NoshDesk Day 3 — "Operations -> Finance -> Terminal Sessions -> Open Session".
/// Until a terminal's session is open for today, POS must refuse to sell there (spec §5).</summary>
public class TerminalSession_Open_Command : IRequest<Result<TerminalSession_Open_Response>>
{
    public Guid TerminalId { get; set; }
    public decimal OpeningFloat { get; set; }
}

public class TerminalSession_Open_Response
{
    public Guid Id { get; set; }
    public Guid TerminalId { get; set; }
    public string TerminalName { get; set; } = string.Empty;
    public DateOnly BusinessDate { get; set; }
    public decimal OpeningFloat { get; set; }
    public DateTime OpenedAt { get; set; }
    public string Status { get; set; } = string.Empty;
}
