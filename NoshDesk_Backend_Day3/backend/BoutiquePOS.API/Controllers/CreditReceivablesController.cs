using BoutiquePOS.API.Authorization;
using BoutiquePOS.Application.Features.CreditReceivables.Collect;
using BoutiquePOS.Application.Features.CreditReceivables.GetAll;
using BoutiquePOS.Application.Features.CreditReceivables.GetSummary;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BoutiquePOS.API.Controllers;

/// <summary>NoshDesk Day 3 — "Operations -> Finance -> Credit" (spec §9).</summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CreditReceivablesController : ControllerBase
{
    private readonly IMediator _mediator;

    public CreditReceivablesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [Authorize(Policy = PolicyNames.OwnerOrManager)]
    public async Task<IActionResult> GetAll([FromQuery] bool outstandingOnly = true)
    {
        var result = await _mediator.Send(new CreditReceivable_GetAll_Query { OutstandingOnly = outstandingOnly });
        return Ok(result.Data);
    }

    [HttpGet("summary")]
    [Authorize(Policy = PolicyNames.OwnerOrManager)]
    public async Task<IActionResult> GetSummary()
    {
        var result = await _mediator.Send(new CreditReceivable_GetSummary_Query());
        return Ok(result.Data);
    }

    [HttpPost("collect")]
    [Authorize(Policy = PolicyNames.OwnerOrManager)]
    public async Task<IActionResult> Collect([FromBody] CreditReceivable_Collect_Command command)
    {
        var result = await _mediator.Send(command);
        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });
        return Ok(result.Data);
    }
}
