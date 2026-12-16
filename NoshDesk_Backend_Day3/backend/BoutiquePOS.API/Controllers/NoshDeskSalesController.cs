using BoutiquePOS.API.Authorization;
using BoutiquePOS.Application.Features.NoshDeskSales.Complete;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BoutiquePOS.API.Controllers;

/// <summary>NoshDesk Day 3 POS — "Charge" action (spec §6-9). Parallel to the boutique
/// SalesController; any authenticated staff role can sell (RequireCashier = Salesperson+).</summary>
[ApiController]
[Route("api/nosh-desk-sales")]
[Authorize]
public class NoshDeskSalesController : ControllerBase
{
    private readonly IMediator _mediator;

    public NoshDeskSalesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("complete")]
    [Authorize(Policy = PolicyNames.RequireCashier)]
    public async Task<IActionResult> Complete([FromBody] NoshDeskSale_Complete_Command command)
    {
        var result = await _mediator.Send(command);
        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });
        return Ok(result.Data);
    }
}
