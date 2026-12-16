using BoutiquePOS.API.Authorization;
using BoutiquePOS.Application.Features.Recipes.GetByProduct;
using BoutiquePOS.Application.Features.Recipes.Upsert;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BoutiquePOS.API.Controllers;

/// <summary>NoshDesk Day 1 — "Product -> Recipe" tab. Full cost-history/versioning engine
/// lands Day 2; this exposes just enough to view/save the current recipe and see its
/// (best-effort) calculated cost.</summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RecipesController : ControllerBase
{
    private readonly IMediator _mediator;

    public RecipesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("by-product/{productId:guid}")]
    [Authorize(Policy = PolicyNames.RequireOwner)]
    public async Task<IActionResult> GetByProduct(Guid productId)
    {
        var result = await _mediator.Send(new Recipe_GetByProduct_Query { ProductId = productId });
        return Ok(result.Data);
    }

    [HttpPut("by-product/{productId:guid}")]
    [Authorize(Policy = PolicyNames.RequireOwner)]
    public async Task<IActionResult> Upsert(Guid productId, [FromBody] Recipe_Upsert_Command command)
    {
        command.ProductId = productId;
        var result = await _mediator.Send(command);
        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });
        return Ok(result.Data);
    }
}
