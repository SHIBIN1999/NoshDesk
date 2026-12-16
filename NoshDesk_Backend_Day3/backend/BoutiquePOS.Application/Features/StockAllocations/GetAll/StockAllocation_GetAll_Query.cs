using BoutiquePOS.Application.Common;
using MediatR;

namespace BoutiquePOS.Application.Features.StockAllocations.GetAll;

/// <summary>NoshDesk Day 2 — "Operations -> Production &amp; Stock -> Allocation" screen,
/// and the "Weekend Bazaar stock" style terminal-stock view.</summary>
public class StockAllocation_GetAll_Query : IRequest<Result<List<StockAllocation_GetAll_Response>>>
{
    public Guid? TerminalId { get; set; }
    /// <summary>When true, only lines with QuantityAtTerminal > 0 are returned (current
    /// stock view). When false, every line ever created is returned (full history/reconciliation view).</summary>
    public bool CurrentOnly { get; set; } = true;
}
