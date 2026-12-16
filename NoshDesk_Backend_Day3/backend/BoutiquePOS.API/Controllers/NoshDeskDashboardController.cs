using BoutiquePOS.API.Authorization;
using BoutiquePOS.Application.Features.Dashboard.GetNoshDeskDashboard;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BoutiquePOS.API.Controllers;

/// <summary>NoshDesk Day 3 — the NoshDesk Dashboard (spec §13). Kept as a new controller
/// (not merged into the existing boutique DashboardController) to avoid disturbing the
/// working boutique dashboard endpoint. Gated to Owner-tier+Manager (not Salesperson) —
/// profit visibility is further restricted inside the handler to Board/Owner only.</summary>
[ApiController]
[Route("api/noshdesk-dashboard")]
[Authorize]
public class NoshDeskDashboardController : ControllerBase
{
    private readonly IMediator _mediator;

    public NoshDeskDashboardController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [Authorize(Policy = PolicyNames.OwnerOrManager)]
    public async Task<IActionResult> Get()
    {
        var result = await _mediator.Send(new GetNoshDeskDashboard_Query());
        return Ok(result.Data);
    }
}
