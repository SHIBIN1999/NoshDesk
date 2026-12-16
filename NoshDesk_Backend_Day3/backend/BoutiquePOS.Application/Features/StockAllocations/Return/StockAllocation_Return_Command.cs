using BoutiquePOS.Application.Common;
using MediatR;

namespace BoutiquePOS.Application.Features.StockAllocations.Return;

/// <summary>NoshDesk Day 2 — "Allocation -> Return" (Terminal -> Central Warehouse).</summary>
public class StockAllocation_Return_Command : IRequest<Result<StockAllocation_ReconcileResponse>>
{
    public Guid StockAllocationLineId { get; set; }
    public decimal Quantity { get; set; }
    public string? Notes { get; set; }
}
