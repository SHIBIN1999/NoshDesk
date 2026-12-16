using BoutiquePOS.Application.Common;
using MediatR;

namespace BoutiquePOS.Application.Features.StockAllocations.Allocate;

/// <summary>NoshDesk Day 2 — "Operations -> Production &amp; Stock -> Allocation -> Allocate"
/// (Central Warehouse -> Terminal).</summary>
public class StockAllocation_Allocate_Command : IRequest<Result<StockAllocation_Allocate_Response>>
{
    public Guid TerminalId { get; set; }
    public Guid ProductionBatchId { get; set; }
    public decimal Quantity { get; set; }
    public string? Notes { get; set; }
}
