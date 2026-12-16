// BoutiquePOS.API/Controllers/ReportsController.cs
// Phase 6 — Owner-only reporting endpoints.
// All endpoints are tenant-aware via ITenantContext (resolved from JWT in handler).
// No hardcoded tenantId, userId, or connection strings.

using BoutiquePOS.API.Authorization;
using BoutiquePOS.Application.Features.Reports.Customers;
using BoutiquePOS.Application.Features.Reports.Inventory;
using BoutiquePOS.Application.Features.Reports.Products;
using BoutiquePOS.Application.Features.Reports.Sales;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BoutiquePOS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = PolicyNames.RequireOwner)]
public class ReportsController : ControllerBase
{
    private readonly ISender _sender;

    public ReportsController(ISender sender)
    {
        _sender = sender;
    }

    // ── 6.2 Sales Report ─────────────────────────────────────────────────────

    /// <summary>
    /// Sales report for a date range.
    /// GroupBy: "Daily" | "Weekly" | "Monthly"
    /// </summary>
    [HttpGet("sales")]
    public async Task<IActionResult> GetSalesReport(
        [FromQuery] string fromDate,
        [FromQuery] string toDate,
        [FromQuery] string groupBy = "Daily",
        CancellationToken ct = default)
    {
        if (!DateOnly.TryParse(fromDate, out var from))
            return BadRequest("Invalid fromDate. Use yyyy-MM-dd format.");

        if (!DateOnly.TryParse(toDate, out var to))
            return BadRequest("Invalid toDate. Use yyyy-MM-dd format.");

        if (from > to)
            return BadRequest("fromDate must not be later than toDate.");

        var validGroupBy = new[] { "Daily", "Weekly", "Monthly" };
        if (!validGroupBy.Contains(groupBy))
            return BadRequest("groupBy must be one of: Daily, Weekly, Monthly.");

        var result = await _sender.Send(new GetSalesReport_Query(from, to, groupBy), ct);
        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.Error);
    }

    // ── 6.3 Inventory — Stock Movement Summary ───────────────────────────────

    /// <summary>
    /// Per-variant stock movement summary: stock-in, adjustments, sales, returns.
    /// fromDate and toDate are optional (omit to get all-time).
    /// </summary>
    [HttpGet("stock-movement")]
    public async Task<IActionResult> GetStockMovement(
        [FromQuery] string? fromDate = null,
        [FromQuery] string? toDate   = null,
        CancellationToken ct = default)
    {
        DateOnly? from = null, to = null;

        if (fromDate is not null && !DateOnly.TryParse(fromDate, out var parsedFrom))
            return BadRequest("Invalid fromDate. Use yyyy-MM-dd format.");
        else if (fromDate is not null)
            from = DateOnly.Parse(fromDate);

        if (toDate is not null && !DateOnly.TryParse(toDate, out var parsedTo))
            return BadRequest("Invalid toDate. Use yyyy-MM-dd format.");
        else if (toDate is not null)
            to = DateOnly.Parse(toDate);

        var result = await _sender.Send(new GetStockMovementSummary_Query(from, to), ct);
        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.Error);
    }

    // ── 6.4 Product Analytics ────────────────────────────────────────────────

    /// <summary>
    /// Top-selling products, slow movers, category performance, variant performance.
    /// </summary>
    [HttpGet("products")]
    public async Task<IActionResult> GetProductAnalytics(
        [FromQuery] string fromDate,
        [FromQuery] string toDate,
        [FromQuery] int    topN = 10,
        CancellationToken ct = default)
    {
        if (!DateOnly.TryParse(fromDate, out var from))
            return BadRequest("Invalid fromDate. Use yyyy-MM-dd format.");

        if (!DateOnly.TryParse(toDate, out var to))
            return BadRequest("Invalid toDate. Use yyyy-MM-dd format.");

        if (topN is < 1 or > 100)
            return BadRequest("topN must be between 1 and 100.");

        var result = await _sender.Send(new GetProductAnalytics_Query(from, to, topN), ct);
        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.Error);
    }

    // ── 6.5 Customer Analytics ───────────────────────────────────────────────

    /// <summary>
    /// Top customers by spend, repeat customers, purchase counts and dates.
    /// Only includes invoices linked to a registered customer.
    /// </summary>
    [HttpGet("customers")]
    public async Task<IActionResult> GetCustomerAnalytics(
        [FromQuery] string fromDate,
        [FromQuery] string toDate,
        [FromQuery] int    topN = 10,
        CancellationToken ct = default)
    {
        if (!DateOnly.TryParse(fromDate, out var from))
            return BadRequest("Invalid fromDate. Use yyyy-MM-dd format.");

        if (!DateOnly.TryParse(toDate, out var to))
            return BadRequest("Invalid toDate. Use yyyy-MM-dd format.");

        if (topN is < 1 or > 100)
            return BadRequest("topN must be between 1 and 100.");

        var result = await _sender.Send(new GetCustomerAnalytics_Query(from, to, topN), ct);
        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.Error);
    }
}
