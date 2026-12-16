using BoutiquePOS.API.Authorization;
using BoutiquePOS.Application.Features.ProductionBatches.Create;
using BoutiquePOS.Application.Features.ProductionBatches.GetAll;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BoutiquePOS.API.Controllers;

/// <summary>NoshDesk Day 2 — "Operations -> Production &amp; Stock -> Production".</summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProductionBatchesController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductionBatchesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [Authorize(Policy = PolicyNames.OwnerOrManager)]
    public async Task<IActionResult> GetAll([FromQuery] Guid? productId)
    {
        var result = await _mediator.Send(new ProductionBatch_GetAll_Query { ProductId = productId });
        return Ok(result.Data);
    }

    [HttpPost]
    [Authorize(Policy = PolicyNames.OwnerOrManager)]
    public async Task<IActionResult> Create([FromBody] ProductionBatch_Create_Command command)
    {
        var result = await _mediator.Send(command);
        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });
        return Ok(result.Data);
    }
}
