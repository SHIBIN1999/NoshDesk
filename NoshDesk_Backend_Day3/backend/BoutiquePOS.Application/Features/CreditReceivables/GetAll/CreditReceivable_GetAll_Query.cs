using BoutiquePOS.Application.Common;
using MediatR;

namespace BoutiquePOS.Application.Features.CreditReceivables.GetAll;

/// <summary>NoshDesk Day 3 — "Operations -> Finance -> Credit" screen list.</summary>
public class CreditReceivable_GetAll_Query : IRequest<Result<List<CreditReceivable_GetAll_Response>>>
{
    /// <summary>When true (default), only Open/PartiallyCollected/Overdue rows are returned.</summary>
    public bool OutstandingOnly { get; set; } = true;
}

public class CreditReceivable_GetAll_Response
{
    public Guid Id { get; set; }
    public Guid SaleId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public string? CustomerReference { get; set; }
    public string TerminalName { get; set; } = string.Empty;
    public DateTime SaleDate { get; set; }
    public decimal OriginalAmount { get; set; }
    public decimal CollectedAmount { get; set; }
    public decimal Balance { get; set; }
    public DateTime? DueDate { get; set; }
    public bool IsOverdue { get; set; }
    public string Status { get; set; } = string.Empty;
}
