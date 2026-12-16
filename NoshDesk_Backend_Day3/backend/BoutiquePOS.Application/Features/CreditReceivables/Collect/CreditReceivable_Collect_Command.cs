using BoutiquePOS.Application.Common;
using MediatR;

namespace BoutiquePOS.Application.Features.CreditReceivables.Collect;

/// <summary>NoshDesk Day 3 — record a partial or full collection against a CreditReceivable.
/// Full write-off workflow is explicitly deferred per spec §9.</summary>
public class CreditReceivable_Collect_Command : IRequest<Result<CreditReceivable_Collect_Response>>
{
    public Guid CreditReceivableId { get; set; }
    public decimal Amount { get; set; }
    public string? Notes { get; set; }
}

public class CreditReceivable_Collect_Response
{
    public Guid Id { get; set; }
    public decimal OriginalAmount { get; set; }
    public decimal CollectedAmount { get; set; }
    public decimal Balance { get; set; }
    public string Status { get; set; } = string.Empty;
}
