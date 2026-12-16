using BoutiquePOS.API.Authorization;
using BoutiquePOS.Application.Features.Reports.GetDailyReport;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BoutiquePOS.API.Controllers;

/// <summary>NoshDesk Day 3 — "Reports -> Daily Report" (spec §14).</summary>
[ApiController]
[Route("api/daily-report")]
[Authorize]
public class DailyReportController : ControllerBase
{
    private readonly IMediator _mediator;

    public DailyReportController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [Authorize(Policy = PolicyNames.OwnerOrManager)]
    public async Task<IActionResult> Get([FromQuery] DateOnly date, [FromQuery] Guid? terminalId)
    {
        var result = await _mediator.Send(new GetDailyReport_Query { Date = date, TerminalId = terminalId });
        return Ok(result.Data);
    }
}
