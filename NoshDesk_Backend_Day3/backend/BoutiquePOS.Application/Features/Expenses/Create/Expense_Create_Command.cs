using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Enums;
using MediatR;

namespace BoutiquePOS.Application.Features.Expenses.Create;

/// <summary>NoshDesk Day 3 — "Operations -> Finance -> Operating Expenses" (spec §10).
/// Deliberately separate from PurchaseLot: raw-material purchases are never classified as
/// an Expense (documented Day 2 business rule) — this only covers true operating spend.</summary>
public class Expense_Create_Command : IRequest<Result<Expense_Create_Response>>
{
    public DateTime ExpenseDate { get; set; } = DateTime.UtcNow;
    public ExpenseScope Scope { get; set; } = ExpenseScope.Common;
    public Guid? TerminalId { get; set; }
    public string Category { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string? PaidBy { get; set; }
    public string? Notes { get; set; }
    public ExpenseClassification Classification { get; set; } = ExpenseClassification.Opex;
}

public class Expense_Create_Response
{
    public Guid Id { get; set; }
    public DateTime ExpenseDate { get; set; }
    public string Scope { get; set; } = string.Empty;
    public string? TerminalName { get; set; }
    public string Category { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}
