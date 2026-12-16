using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Entities.Finance;
using BoutiquePOS.Domain.Enums;
using BoutiquePOS.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.TerminalSessions.Open;

public class TerminalSession_Open_Handler
    : IRequestHandler<TerminalSession_Open_Command, Result<TerminalSession_Open_Response>>
{
    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserContext _currentUserContext;

    public TerminalSession_Open_Handler(IAppDbContext context, ITenantContext tenantContext, ICurrentUserContext currentUserContext)
    {
        _context = context;
        _tenantContext = tenantContext;
        _currentUserContext = currentUserContext;
    }

    public async Task<Result<TerminalSession_Open_Response>> Handle(
        TerminalSession_Open_Command request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        var terminal = await _context.Terminals
            .FirstOrDefaultAsync(t => t.Id == request.TerminalId && t.TenantId == tenantId, cancellationToken);
        if (terminal is null)
            return Result<TerminalSession_Open_Response>.Failure("Terminal not found.");

        // IST business date, matching the convention already used for invoicing
        // (CompleteSale_Handler converts UTC->IST for the same reason).
        var istZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
        var istNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, istZone);
        var businessDate = DateOnly.FromDateTime(istNow);

        var alreadyOpen = await _context.TerminalSessions
            .AnyAsync(s => s.TenantId == tenantId && s.TerminalId == request.TerminalId
                        && s.BusinessDate == businessDate && s.Status == TerminalSessionStatus.Open,
                cancellationToken);
        if (alreadyOpen)
            return Result<TerminalSession_Open_Response>.Failure(
                $"{terminal.Name} already has an open session for {businessDate:d}.");

        var session = new TerminalSession
        {
            TenantId = tenantId,
            TerminalId = request.TerminalId,
            BusinessDate = businessDate,
            OpenedByUserId = _currentUserContext.UserId,
            OpeningFloat = request.OpeningFloat,
            OpenedAt = DateTime.UtcNow,
            ExpectedCash = request.OpeningFloat,
            Status = TerminalSessionStatus.Open
        };
        _context.TerminalSessions.Add(session);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<TerminalSession_Open_Response>.Success(new TerminalSession_Open_Response
        {
            Id = session.Id,
            TerminalId = terminal.Id,
            TerminalName = terminal.Name,
            BusinessDate = session.BusinessDate,
            OpeningFloat = session.OpeningFloat,
            OpenedAt = session.OpenedAt,
            Status = session.Status.ToString()
        });
    }
}
