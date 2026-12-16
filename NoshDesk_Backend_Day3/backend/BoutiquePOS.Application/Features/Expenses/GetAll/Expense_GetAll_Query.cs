using BoutiquePOS.Application.Common;
using MediatR;

namespace BoutiquePOS.Application.Features.Expenses.GetAll;

public class Expense_GetAll_Query : IRequest<Result<List<Expense_GetAll_Response>>>
{
    public Guid? TerminalId { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}

public class Expense_GetAll_Response
{
    public Guid Id { get; set; }
    public DateTime ExpenseDate { get; set; }
    public string Scope { get; set; } = string.Empty;
    public string? TerminalName { get; set; }
    public string Category { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string? PaidBy { get; set; }
    public string? Notes { get; set; }
    public string Classification { get; set; } = string.Empty;
}
