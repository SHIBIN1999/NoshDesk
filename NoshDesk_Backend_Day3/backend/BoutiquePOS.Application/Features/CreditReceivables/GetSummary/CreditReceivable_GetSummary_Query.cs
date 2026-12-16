using BoutiquePOS.Application.Common;
using MediatR;

namespace BoutiquePOS.Application.Features.CreditReceivables.GetSummary;

/// <summary>NoshDesk Day 3 — Credit screen summary cards (spec §9: Total Invoiced,
/// Collected, Outstanding, Overdue, Due This Week).</summary>
public class CreditReceivable_GetSummary_Query : IRequest<Result<CreditReceivable_GetSummary_Response>> { }

public class CreditReceivable_GetSummary_Response
{
    public decimal TotalInvoiced { get; set; }
    public decimal TotalCollected { get; set; }
    public decimal TotalOutstanding { get; set; }
    public decimal Overdue { get; set; }
    public decimal DueThisWeek { get; set; }
}
