using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.CreditReceivables.GetSummary;

public class CreditReceivable_GetSummary_Handler
    : IRequestHandler<CreditReceivable_GetSummary_Query, Result<CreditReceivable_GetSummary_Response>>
{
    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public CreditReceivable_GetSummary_Handler(IAppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<Result<CreditReceivable_GetSummary_Response>> Handle(
        CreditReceivable_GetSummary_Query request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;
        var now = DateTime.UtcNow;
        var weekFromNow = now.AddDays(7);

        var all = await _context.CreditReceivables
            .Where(c => c.TenantId == tenantId)
            .Select(c => new { c.OriginalAmount, c.CollectedAmount, c.Balance, c.DueDate })
            .ToListAsync(cancellationToken);

        var response = new CreditReceivable_GetSummary_Response
        {
            TotalInvoiced = all.Sum(c => c.OriginalAmount),
            TotalCollected = all.Sum(c => c.CollectedAmount),
            TotalOutstanding = all.Sum(c => c.Balance),
            Overdue = all.Where(c => c.Balance > 0 && c.DueDate.HasValue && c.DueDate.Value < now).Sum(c => c.Balance),
            DueThisWeek = all.Where(c => c.Balance > 0 && c.DueDate.HasValue && c.DueDate.Value >= now && c.DueDate.Value <= weekFromNow).Sum(c => c.Balance)
        };

        return Result<CreditReceivable_GetSummary_Response>.Success(response);
    }
}
