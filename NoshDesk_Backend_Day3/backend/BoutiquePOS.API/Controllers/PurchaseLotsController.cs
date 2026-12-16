using BoutiquePOS.API.Authorization;
using BoutiquePOS.Application.Features.PurchaseLots.Create;
using BoutiquePOS.Application.Features.PurchaseLots.GetAll;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BoutiquePOS.API.Controllers;

/// <summary>NoshDesk Day 2 — "Operations -> Finance -> Purchases -> + Record Purchase".</summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PurchaseLotsController : ControllerBase
{
    private readonly IMediator _mediator;

    public PurchaseLotsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [Authorize(Policy = PolicyNames.OwnerOrManager)]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new PurchaseLot_GetAll_Query());
        return Ok(result.Data);
    }

    [HttpPost]
    [Authorize(Policy = PolicyNames.OwnerOrManager)]
    public async Task<IActionResult> Create([FromBody] PurchaseLot_Create_Command command)
    {
        var result = await _mediator.Send(command);
        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });
        return Ok(result.Data);
    }
}
