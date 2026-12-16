using BoutiquePOS.API.Authorization;
using BoutiquePOS.Application.Features.Billing.CompleteSale;
using BoutiquePOS.Application.Features.Billing.GetSaleById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BoutiquePOS.API.Controllers;

[ApiController]
[Route("api/sales")]
[Authorize]
public class SalesController : ControllerBase
{
    private readonly IMediator _mediator;

    public SalesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Completes a sale: validates stock and payment, persists Sale/SaleItems/Payment/Invoice,
    /// and deducts inventory — all in one atomic transaction.
    /// </summary>
    [HttpPost]
    [Authorize(Policy = PolicyNames.RequireCashier)]
    public async Task<IActionResult> CompleteSale(CompleteSale_Command command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });

        return Ok(result.Data);
    }

    [HttpGet("{id}")]
    [Authorize(Policy = PolicyNames.RequireCashier)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetSaleById_Query { SaleId = id }, cancellationToken);

        if (!result.IsSuccess)
            return NotFound(new { error = result.Error });

        return Ok(result.Data);
    }
}
