using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Enums;
using BoutiquePOS.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.TerminalSessions.Close;

public class TerminalSession_Close_Handler
    : IRequestHandler<TerminalSession_Close_Command, Result<TerminalSession_Close_Response>>
{
    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserContext _currentUserContext;

    public TerminalSession_Close_Handler(IAppDbContext context, ITenantContext tenantContext, ICurrentUserContext currentUserContext)
    {
        _context = context;
        _tenantContext = tenantContext;
        _currentUserContext = currentUserContext;
    }

    public async Task<Result<TerminalSession_Close_Response>> Handle(
        TerminalSession_Close_Command request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        var session = await _context.TerminalSessions
            .FirstOrDefaultAsync(s => s.Id == request.TerminalSessionId && s.TenantId == tenantId, cancellationToken);
        if (session is null)
            return Result<TerminalSession_Close_Response>.Failure("Terminal session not found.");
        if (session.Status == TerminalSessionStatus.Closed)
            return Result<TerminalSession_Close_Response>.Failure("This session is already closed.");

        // Spec §12: Expected Cash = Opening Float + Cash Sales(CashIn) + CashIn - CashOut - Withdrawals
        // CashIn/CashOut/Withdrawals are accumulated live by the sale handler as cash sales
        // happen against this session, so ExpectedCash is simply recomputed here from the
        // session's own running totals rather than re-summing every sale.
        var expectedCash = session.OpeningFloat + session.CashIn - session.CashOut - session.Withdrawals;
        var difference = request.CountedCash - expectedCash;

        if (difference != 0 && string.IsNullOrWhiteSpace(request.ClosingNote))
            return Result<TerminalSession_Close_Response>.Failure(
                $"Counted cash (₹{request.CountedCash}) differs from expected (₹{expectedCash}) by ₹{difference} — a closing note is required to explain the difference.");

        session.ExpectedCash = expectedCash;
        session.CountedCash = request.CountedCash;
        session.Difference = difference;
        session.ClosingNote = request.ClosingNote;
        session.ClosedAt = DateTime.UtcNow;
        session.Status = TerminalSessionStatus.Closed;

        await _context.SaveChangesAsync(cancellationToken);

        return Result<TerminalSession_Close_Response>.Success(new TerminalSession_Close_Response
        {
            Id = session.Id,
            OpeningFloat = session.OpeningFloat,
            CashIn = session.CashIn,
            CashOut = session.CashOut,
            Withdrawals = session.Withdrawals,
            ExpectedCash = session.ExpectedCash,
            CountedCash = session.CountedCash.Value,
            Difference = session.Difference.Value,
            ClosedAt = session.ClosedAt!.Value,
            Status = session.Status.ToString()
        });
    }
}
