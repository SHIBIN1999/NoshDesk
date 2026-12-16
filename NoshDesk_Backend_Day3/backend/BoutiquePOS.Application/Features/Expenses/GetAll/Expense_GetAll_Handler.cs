using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.Expenses.GetAll;

public class Expense_GetAll_Handler : IRequestHandler<Expense_GetAll_Query, Result<List<Expense_GetAll_Response>>>
{
    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public Expense_GetAll_Handler(IAppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<Result<List<Expense_GetAll_Response>>> Handle(
        Expense_GetAll_Query request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        var query = _context.Expenses
            .Include(e => e.Terminal)
            .Where(e => e.TenantId == tenantId);

        if (request.TerminalId.HasValue)
            query = query.Where(e => e.TerminalId == request.TerminalId.Value);
        if (request.FromDate.HasValue)
            query = query.Where(e => e.ExpenseDate >= request.FromDate.Value);
        if (request.ToDate.HasValue)
            query = query.Where(e => e.ExpenseDate <= request.ToDate.Value);

        var expenses = await query
            .OrderByDescending(e => e.ExpenseDate)
            .Select(e => new Expense_GetAll_Response
            {
                Id = e.Id,
                ExpenseDate = e.ExpenseDate,
                Scope = e.Scope.ToString(),
                TerminalName = e.Terminal != null ? e.Terminal.Name : null,
                Category = e.Category,
                Amount = e.Amount,
                PaidBy = e.PaidBy,
                Notes = e.Notes,
                Classification = e.Classification.ToString()
            })
            .ToListAsync(cancellationToken);

        return Result<List<Expense_GetAll_Response>>.Success(expenses);
    }
}
