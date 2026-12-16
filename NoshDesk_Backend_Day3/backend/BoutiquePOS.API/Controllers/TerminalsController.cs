using BoutiquePOS.API.Authorization;
using BoutiquePOS.Application.Features.Terminals.Create;
using BoutiquePOS.Application.Features.Terminals.GetAll;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BoutiquePOS.API.Controllers;

/// <summary>NoshDesk Day 1 — "Business Setup -> Sales Terminals" screen.</summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TerminalsController : ControllerBase
{
    private readonly IMediator _mediator;

    public TerminalsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [Authorize(Policy = PolicyNames.RequireCashier)]
    public async Task<IActionResult> GetAll([FromQuery] bool? isActive = true)
    {
        var result = await _mediator.Send(new Terminal_GetAll_Query { IsActive = isActive });
        return Ok(result.Data);
    }

    [HttpPost]
    [Authorize(Policy = PolicyNames.RequireOwner)]
    public async Task<IActionResult> Create([FromBody] Terminal_Create_Command command)
    {
        var result = await _mediator.Send(command);
        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });
        return Ok(result.Data);
    }
}
