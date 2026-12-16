using BoutiquePOS.API.Authorization;
using BoutiquePOS.Application.Features.Expenses.Create;
using BoutiquePOS.Application.Features.Expenses.GetAll;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BoutiquePOS.API.Controllers;

/// <summary>NoshDesk Day 3 — "Operations -> Finance -> Operating Expenses" (spec §10).</summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ExpensesController : ControllerBase
{
    private readonly IMediator _mediator;

    public ExpensesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [Authorize(Policy = PolicyNames.OwnerOrManager)]
    public async Task<IActionResult> GetAll([FromQuery] Guid? terminalId, [FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate)
    {
        var result = await _mediator.Send(new Expense_GetAll_Query { TerminalId = terminalId, FromDate = fromDate, ToDate = toDate });
        return Ok(result.Data);
    }

    [HttpPost]
    [Authorize(Policy = PolicyNames.OwnerOrManager)]
    public async Task<IActionResult> Create([FromBody] Expense_Create_Command command)
    {
        var result = await _mediator.Send(command);
        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });
        return Ok(result.Data);
    }
}
