using BoutiquePOS.API.Authorization;
using BoutiquePOS.Application.Features.TerminalSessions.Close;
using BoutiquePOS.Application.Features.TerminalSessions.GetAll;
using BoutiquePOS.Application.Features.TerminalSessions.Open;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BoutiquePOS.API.Controllers;

/// <summary>NoshDesk Day 3 — "Operations -> Finance -> Terminal Sessions".</summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TerminalSessionsController : ControllerBase
{
    private readonly IMediator _mediator;

    public TerminalSessionsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [Authorize(Policy = PolicyNames.RequireCashier)]
    public async Task<IActionResult> GetAll([FromQuery] Guid? terminalId, [FromQuery] bool currentOnly = true)
    {
        var result = await _mediator.Send(new TerminalSession_GetAll_Query { TerminalId = terminalId, CurrentOnly = currentOnly });
        return Ok(result.Data);
    }

    [HttpPost("open")]
    [Authorize(Policy = PolicyNames.OwnerOrManager)]
    public async Task<IActionResult> Open([FromBody] TerminalSession_Open_Command command)
    {
        var result = await _mediator.Send(command);
        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });
        return Ok(result.Data);
    }

    [HttpPost("close")]
    [Authorize(Policy = PolicyNames.OwnerOrManager)]
    public async Task<IActionResult> Close([FromBody] TerminalSession_Close_Command command)
    {
        var result = await _mediator.Send(command);
        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });
        return Ok(result.Data);
    }
}
