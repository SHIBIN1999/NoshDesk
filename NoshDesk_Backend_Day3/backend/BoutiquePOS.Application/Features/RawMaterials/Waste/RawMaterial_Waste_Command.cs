using BoutiquePOS.Application.Common;
using MediatR;

namespace BoutiquePOS.Application.Features.RawMaterials.Waste;

/// <summary>
/// NoshDesk Day 2 — "Operations -> Inventory -> Raw Materials -> Waste".
/// Consumes stock FEFO (first-expiry-first-out — oldest/soonest-expiring purchase lot
/// consumed first; lots with no expiry date are treated as expiring last), which is the
/// documented, deterministic consumption order used by both this action and
/// ProductionBatch creation (see ProductionBatch_Create_Handler).
/// </summary>
public class RawMaterial_Waste_Command : IRequest<Result<RawMaterial_Waste_Response>>
{
    public Guid RawMaterialId { get; set; }
    public decimal Quantity { get; set; }
    public string Reason { get; set; } = string.Empty;
    public DateTime? WasteDate { get; set; }
}
