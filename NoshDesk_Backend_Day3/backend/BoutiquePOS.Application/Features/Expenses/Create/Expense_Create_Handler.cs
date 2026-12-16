using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Entities.Finance;
using BoutiquePOS.Domain.Enums;
using BoutiquePOS.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.Expenses.Create;

public class Expense_Create_Handler : IRequestHandler<Expense_Create_Command, Result<Expense_Create_Response>>
{
    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserContext _currentUserContext;

    public Expense_Create_Handler(IAppDbContext context, ITenantContext tenantContext, ICurrentUserContext currentUserContext)
    {
        _context = context;
        _tenantContext = tenantContext;
        _currentUserContext = currentUserContext;
    }

    public async Task<Result<Expense_Create_Response>> Handle(
        Expense_Create_Command request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        Domain.Entities.Terminals.Terminal? terminal = null;
        if (request.TerminalId.HasValue)
        {
            terminal = await _context.Terminals
                .FirstOrDefaultAsync(t => t.Id == request.TerminalId.Value && t.TenantId == tenantId, cancellationToken);
            if (terminal is null)
                return Result<Expense_Create_Response>.Failure("Terminal not found.");
        }

        var expense = new Expense
        {
            TenantId = tenantId,
            ExpenseDate = request.ExpenseDate,
            Scope = request.Scope,
            TerminalId = request.Scope == ExpenseScope.Terminal ? request.TerminalId : null,
            Category = request.Category.Trim(),
            Amount = request.Amount,
            PaidBy = request.PaidBy?.Trim(),
            Notes = request.Notes?.Trim(),
            Classification = request.Classification,
            CreatedByUserId = _currentUserContext.UserId
        };
        _context.Expenses.Add(expense);

        // Terminal-scoped expenses paid in cash reduce what should physically be in that
        // terminal's till — feeds Terminal Session close reconciliation (spec §12: Expected
        // Cash = ... - Cash Out). Only affects a session that's actually open right now;
        // an expense against a closed/non-existent session doesn't retroactively change it.
        if (request.Scope == ExpenseScope.Terminal && request.TerminalId.HasValue
            && (request.PaidBy?.Contains("Cash", StringComparison.OrdinalIgnoreCase) ?? false))
        {
            var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            var businessDate = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone));

            var openSession = await _context.TerminalSessions
                .FirstOrDefaultAsync(s => s.TenantId == tenantId && s.TerminalId == request.TerminalId.Value
                                        && s.BusinessDate == businessDate && s.Status == TerminalSessionStatus.Open,
                    cancellationToken);
            if (openSession is not null)
                openSession.CashOut += request.Amount;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result<Expense_Create_Response>.Success(new Expense_Create_Response
        {
            Id = expense.Id,
            ExpenseDate = expense.ExpenseDate,
            Scope = expense.Scope.ToString(),
            TerminalName = terminal?.Name,
            Category = expense.Category,
            Amount = expense.Amount
        });
    }
}
