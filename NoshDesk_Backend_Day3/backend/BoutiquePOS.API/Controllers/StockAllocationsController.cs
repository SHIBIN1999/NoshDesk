using BoutiquePOS.API.Authorization;
using BoutiquePOS.Application.Features.StockAllocations.Allocate;
using BoutiquePOS.Application.Features.StockAllocations.GetAll;
using BoutiquePOS.Application.Features.StockAllocations.Return;
using BoutiquePOS.Application.Features.StockAllocations.Waste;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BoutiquePOS.API.Controllers;

/// <summary>NoshDesk Day 2 — "Operations -> Production &amp; Stock -> Allocation".</summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class StockAllocationsController : ControllerBase
{
    private readonly IMediator _mediator;

    public StockAllocationsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [Authorize(Policy = PolicyNames.RequireCashier)]
    public async Task<IActionResult> GetAll([FromQuery] Guid? terminalId, [FromQuery] bool currentOnly = true)
    {
        var result = await _mediator.Send(new StockAllocation_GetAll_Query { TerminalId = terminalId, CurrentOnly = currentOnly });
        return Ok(result.Data);
    }

    [HttpPost("allocate")]
    [Authorize(Policy = PolicyNames.OwnerOrManager)]
    public async Task<IActionResult> Allocate([FromBody] StockAllocation_Allocate_Command command)
    {
        var result = await _mediator.Send(command);
        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });
        return Ok(result.Data);
    }

    [HttpPost("return")]
    [Authorize(Policy = PolicyNames.OwnerOrManager)]
    public async Task<IActionResult> Return([FromBody] StockAllocation_Return_Command command)
    {
        var result = await _mediator.Send(command);
        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });
        return Ok(result.Data);
    }

    [HttpPost("waste")]
    [Authorize(Policy = PolicyNames.OwnerOrManager)]
    public async Task<IActionResult> Waste([FromBody] StockAllocation_Waste_Command command)
    {
        var result = await _mediator.Send(command);
        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });
        return Ok(result.Data);
    }
}
