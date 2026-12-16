using BoutiquePOS.Application.Features.Returns.GetReturnById;
using BoutiquePOS.Application.Features.Returns.GetReturnHistory;
using BoutiquePOS.Application.Features.Returns.GetReturnableSaleItems;
using BoutiquePOS.Application.Features.Returns.ProcessExchange;
using BoutiquePOS.Application.Features.Returns.ProcessReturn;
using BoutiquePOS.Application.Features.Returns.RecordRefund;
using BoutiquePOS.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BoutiquePOS.API.Controllers;

/// <summary>
/// Phase 5 — Returns, Exchanges, and Refund Recording.
/// Phase 7 — added invoice-number lookup for receipt reprint flow.
/// All endpoints are tenant-isolated via ITenantContext (resolved from JWT).
/// No tenantId is accepted in the request body or URL.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReturnsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ReturnsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Returns all sale items eligible for return against a completed invoice,
    /// including already-returned quantities so the UI can show remaining returnableQty.
    /// </summary>
    [HttpGet("invoice/{saleId:guid}/items")]
    [Authorize(Policy = "RequireCashier")]
    public async Task<IActionResult> GetReturnableItems(Guid saleId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetReturnableSaleItems_Query { SaleId = saleId },
            cancellationToken);

        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.Error);
    }

    /// <summary>
    /// Lookup returnable items by invoice number e.g. INV-000023.
    /// Cashiers can search by invoice number instead of UUID.
    /// </summary>
    [HttpGet("by-invoice-number/{invoiceNumber}/items")]
    [Authorize(Policy = "RequireCashier")]
    public async Task<IActionResult> GetReturnableItemsByInvoiceNumber(
        string invoiceNumber,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetReturnableSaleItems_Query { InvoiceNumber = invoiceNumber },
            cancellationToken);

        return result.IsSuccess ? Ok(result.Data) : NotFound(result.Error);
    }

    /// <summary>
    /// Processes a standard return (no replacement item).
    /// Creates SaleReturn + SaleReturnItems, reverses inventory, writes InventoryLedger
    /// and ReturnLedger rows. Original Sale and SaleItem records are never modified.
    /// </summary>
    [HttpPost]
    [Authorize(Policy = "RequireCashier")]
    public async Task<IActionResult> ProcessReturn(
        [FromBody] ProcessReturn_Command command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetReturnById), new { id = result.Data!.SaleReturnId }, result.Data)
            : BadRequest(result.Error);
    }

    /// <summary>
    /// Processes an exchange: returns one or more items and issues a replacement variant.
    /// Both the return-side and issue-side inventory movements are written atomically.
    /// </summary>
    [HttpPost("exchange")]
    [Authorize(Policy = "RequireCashier")]
    public async Task<IActionResult> ProcessExchange(
        [FromBody] ProcessExchange_Command command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetReturnById), new { id = result.Data!.SaleReturnId }, result.Data)
            : BadRequest(result.Error);
    }

    /// <summary>
    /// Records a refund (Cash / UPI / StoreCredit) against an approved SaleReturn.
    /// Exactly one refund per return is permitted. Updates SaleReturn.Status to Refunded.
    /// </summary>
    [HttpPost("{returnId:guid}/refund")]
    [Authorize(Policy = "RequireCashier")]
    public async Task<IActionResult> RecordRefund(
        Guid returnId,
        [FromBody] RecordRefund_Command command,
        CancellationToken cancellationToken)
    {
        command.SaleReturnId = returnId;
        var result = await _mediator.Send(command, cancellationToken);
        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.Error);
    }

    /// <summary>
    /// Full detail view of a single return: items, exchange (if any), refund (if any),
    /// and every ReturnLedger entry written by this return.
    /// </summary>
    [HttpGet("{id:guid}")]
    [Authorize(Policy = "RequireCashier")]
    public async Task<IActionResult> GetReturnById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetReturnById_Query { ReturnId = id }, cancellationToken);
        return result.IsSuccess ? Ok(result.Data) : NotFound(result.Error);
    }

    /// <summary>
    /// Paginated return history for the tenant.
    /// Optional filters: fromDate, toDate, invoiceNumber, status.
    /// </summary>
    [HttpGet]
    [Authorize(Policy = "RequireCashier")]
    public async Task<IActionResult> GetReturnHistory(
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate,
        [FromQuery] string? invoiceNumber,
        [FromQuery] ReturnStatus? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = new GetReturnHistory_Query
        {
            FromDate      = fromDate,
            ToDate        = toDate,
            InvoiceNumber = invoiceNumber,
            Status        = status,
            Page          = page,
            PageSize      = pageSize
        };
        var result = await _mediator.Send(query, cancellationToken);
        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.Error);
    }
}
