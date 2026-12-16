using BoutiquePOS.Application.Common;
using MediatR;

namespace BoutiquePOS.Application.Features.ProductionBatches.Create;

/// <summary>
/// NoshDesk Day 2 — "Operations -> Production &amp; Stock -> Production -> + Add Batch".
/// The single most important Day 2 operation: within one atomic transaction, consumes
/// recipe raw materials (FEFO), snapshots a real batch cost, and adds finished stock to
/// Central Warehouse. See ProductionBatch_Create_Handler for the full transaction.
/// </summary>
public class ProductionBatch_Create_Command : IRequest<Result<ProductionBatch_Create_Response>>
{
    public Guid ProductId { get; set; }

    /// <summary>true = cost/consume via the product's active Recipe. false = manual cost
    /// entry, no raw-material consumption (e.g. a Standard/SupplyItem product being added
    /// to Central stock directly).</summary>
    public bool UseRecipe { get; set; } = true;

    /// <summary>Required when UseRecipe is false.</summary>
    public decimal? ManualUnitCost { get; set; }

    public decimal ActualYield { get; set; }
    public DateTime ManufactureDate { get; set; } = DateTime.UtcNow;
    public Guid? ProducedByUserId { get; set; }
    public string? Notes { get; set; }
}
