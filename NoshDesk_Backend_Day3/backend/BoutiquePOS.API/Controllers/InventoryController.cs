using BoutiquePOS.Application.Features.Inventory.GetCurrentStock;
using BoutiquePOS.Application.Features.Inventory.GetInventoryLedger;
using BoutiquePOS.Application.Features.Inventory.GetInventoryValuation;
using BoutiquePOS.Application.Features.Inventory.GetLowStock;
using BoutiquePOS.Application.Features.Inventory.StockAdjustment;
using BoutiquePOS.Application.Features.Inventory.GetCentralProductStock;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BoutiquePOS.API.Authorization;

namespace BoutiquePOS.API.Controllers;

[ApiController]
[Route("api/inventory")]
[Authorize]
public class InventoryController : ControllerBase
{
    private readonly IMediator _mediator;

    public InventoryController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// NoshDesk Day 2 — "Operations -> Inventory -> Products" operational finished-stock
    /// view (Central Warehouse + allocated-to-terminal totals), distinct from the
    /// Business Setup -> Products master-data screen.
    /// </summary>
    [HttpGet("central-products")]
    // NoshDesk Day 3 fix: loosened from OwnerOrManager to RequireCashier. This endpoint only
    // returns stock quantities (no cost/margin data), and the NoshDesk POS product grid needs
    // it for ANY seller — including Salesperson, who is POS-only per spec §3 — when the
    // selected channel is Central/Online. Restricting it to Manager+ would have silently
    // broken POS for Salesperson on that channel.
    [Authorize(Policy = PolicyNames.RequireCashier)]
    public async Task<IActionResult> GetCentralProductStock()
    {
        var result = await _mediator.Send(new GetCentralProductStock_Query());
        return Ok(result.Data);
    }

    /// <summary>
    /// Returns current on-hand stock. Optionally filter by variant or product.
    /// </summary>
    [HttpGet("current-stock")]
    [Authorize(Policy = PolicyNames.RequireCashier)]
    public async Task<IActionResult> GetCurrentStock(
        [FromQuery] Guid? productVariantId,
        [FromQuery] Guid? productId,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetCurrentStock_Query
            {
                ProductVariantId = productVariantId,
                ProductId = productId
            },
            cancellationToken);

        return Ok(result.Data);
    }

    /// <summary>
    /// Returns the full inventory ledger (audit log). Optionally filter by variant, product,
    /// raw material, and date range. NoshDesk Day 2: now also returns Product/RawMaterial-based
    /// movements (purchases, production, allocation), not just boutique ProductVariant sales.
    /// </summary>
    [HttpGet("ledger")]
    [Authorize(Policy = PolicyNames.RequireManager)]
    public async Task<IActionResult> GetLedger(
        [FromQuery] Guid? productVariantId,
        [FromQuery] Guid? productId,
        [FromQuery] Guid? rawMaterialId,
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetInventoryLedger_Query
            {
                ProductVariantId = productVariantId,
                ProductId = productId,
                RawMaterialId = rawMaterialId,
                FromDate = fromDate,
                ToDate = toDate
            },
            cancellationToken);

        return Ok(result.Data);
    }

    /// <summary>
    /// Returns inventory valuation summary (total value = qty × cost price per variant).
    /// </summary>
    [HttpGet("valuation")]
    [Authorize(Policy = PolicyNames.RequireManager)]
    public async Task<IActionResult> GetValuation(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetInventoryValuation_Query(),
            cancellationToken);

        return Ok(result.Data);
    }

    /// <summary>
    /// Returns all variants whose on-hand quantity is at or below their configured threshold.
    /// </summary>
    [HttpGet("low-stock")]
    [Authorize(Policy = PolicyNames.RequireCashier)]
    public async Task<IActionResult> GetLowStock(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetLowStock_Query(),
            cancellationToken);

        return Ok(result.Data);
    }

    /// <summary>
    /// Applies a signed stock adjustment (damage, loss, theft, correction, found stock).
    /// </summary>
    [HttpPost("adjustments")]
    [Authorize(Policy = PolicyNames.RequireManager)]
    public async Task<IActionResult> AdjustStock(
        [FromBody] AdjustStock_Command command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });

        return Ok(result.Data);
    }
}
