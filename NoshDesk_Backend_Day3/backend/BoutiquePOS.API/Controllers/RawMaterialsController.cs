using BoutiquePOS.API.Authorization;
using BoutiquePOS.Application.Features.RawMaterials.Create;
using BoutiquePOS.Application.Features.RawMaterials.GetAll;
using BoutiquePOS.Application.Features.RawMaterials.Update;
using BoutiquePOS.Application.Features.RawMaterials.Waste;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BoutiquePOS.API.Controllers;

/// <summary>
/// NoshDesk Day 1 — "Operations -> Inventory -> Raw Materials" screen.
/// Stock is always derived from PurchaseLotItem.QuantityRemaining (see RawMaterial.cs);
/// this controller never accepts a direct stock-quantity edit.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RawMaterialsController : ControllerBase
{
    private readonly IMediator _mediator;

    public RawMaterialsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [Authorize(Policy = PolicyNames.OwnerOrManager)]
    public async Task<IActionResult> GetAll([FromQuery] bool? isActive = true)
    {
        var result = await _mediator.Send(new RawMaterial_GetAll_Query { IsActive = isActive });
        return Ok(result.Data);
    }

    [HttpPost]
    [Authorize(Policy = PolicyNames.OwnerOrManager)]
    public async Task<IActionResult> Create([FromBody] RawMaterial_Create_Command command)
    {
        var result = await _mediator.Send(command);
        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });
        return Ok(result.Data);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = PolicyNames.OwnerOrManager)]
    public async Task<IActionResult> Update(Guid id, [FromBody] RawMaterial_Update_Command command)
    {
        command.Id = id;
        var result = await _mediator.Send(command);
        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });
        return Ok(new { message = "Raw material updated." });
    }

    // NoshDesk Day 2 — "Operations -> Inventory -> Raw Materials -> Waste"
    [HttpPost("{id:guid}/waste")]
    [Authorize(Policy = PolicyNames.OwnerOrManager)]
    public async Task<IActionResult> Waste(Guid id, [FromBody] RawMaterial_Waste_Command command)
    {
        command.RawMaterialId = id;
        var result = await _mediator.Send(command);
        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });
        return Ok(result.Data);
    }
}
