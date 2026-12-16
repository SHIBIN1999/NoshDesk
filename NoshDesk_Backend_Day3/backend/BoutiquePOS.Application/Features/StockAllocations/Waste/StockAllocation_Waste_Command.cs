using BoutiquePOS.Application.Common;
using BoutiquePOS.Application.Features.StockAllocations.Return;
using MediatR;

namespace BoutiquePOS.Application.Features.StockAllocations.Waste;

/// <summary>NoshDesk Day 2 — "Allocation -> Waste" (Terminal stock -> Waste; stock is
/// destroyed, not returned to Central).</summary>
public class StockAllocation_Waste_Command : IRequest<Result<StockAllocation_ReconcileResponse>>
{
    public Guid StockAllocationLineId { get; set; }
    public decimal Quantity { get; set; }
    public string Reason { get; set; } = string.Empty;
}
