using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Enums;
using BoutiquePOS.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.TerminalSessions.GetAll;

public class TerminalSession_GetAll_Handler
    : IRequestHandler<TerminalSession_GetAll_Query, Result<List<TerminalSession_GetAll_Response>>>
{
    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public TerminalSession_GetAll_Handler(IAppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<Result<List<TerminalSession_GetAll_Response>>> Handle(
        TerminalSession_GetAll_Query request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        var query = _context.TerminalSessions
            .Include(s => s.Terminal)
            .Where(s => s.TenantId == tenantId);

        if (request.TerminalId.HasValue)
            query = query.Where(s => s.TerminalId == request.TerminalId.Value);
        if (request.CurrentOnly)
            query = query.Where(s => s.Status == TerminalSessionStatus.Open);

        var sessions = await query.OrderByDescending(s => s.OpenedAt).ToListAsync(cancellationToken);

        var userIds = sessions.Select(s => s.OpenedByUserId).Distinct().ToList();
        var users = await _context.Users
            .Where(u => u.TenantId == tenantId && userIds.Contains(u.Id))
            .Select(u => new { u.Id, u.FullName })
            .ToDictionaryAsync(u => u.Id, u => u.FullName, cancellationToken);

        var response = sessions.Select(s => new TerminalSession_GetAll_Response
        {
            Id = s.Id,
            TerminalId = s.TerminalId,
            TerminalName = s.Terminal.Name,
            BusinessDate = s.BusinessDate,
            OpenedByName = users.TryGetValue(s.OpenedByUserId, out var name) ? name : "Unknown",
            OpeningFloat = s.OpeningFloat,
            OpenedAt = s.OpenedAt,
            CashIn = s.CashIn,
            CashOut = s.CashOut,
            Withdrawals = s.Withdrawals,
            // Fix: while a session is still Open, s.ExpectedCash on the entity is frozen at
            // whatever it was set to when the session opened (= OpeningFloat) — CashIn/CashOut
            // update live as sales/expenses happen, but nothing re-persists ExpectedCash until
            // Close actually runs and commits the final figure. Returning the stale stored
            // value here made the list (and the Close dialog's pre-filled "Expected Cash",
            // which reads straight from this response) show a frozen, wrong number all day.
            // For a Closed session the stored value is correct and final, so it's used as-is;
            // for an Open session, the same formula Close will use is computed live instead.
            ExpectedCash = s.Status == TerminalSessionStatus.Open
                ? s.OpeningFloat + s.CashIn - s.CashOut - s.Withdrawals
                : s.ExpectedCash,
            CountedCash = s.CountedCash,
            Difference = s.Difference,
            ClosedAt = s.ClosedAt,
            Status = s.Status.ToString()
        }).ToList();

        return Result<List<TerminalSession_GetAll_Response>>.Success(response);
    }
}