using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Entities.Terminals;
using BoutiquePOS.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.Terminals.Create;

public class Terminal_Create_Handler : IRequestHandler<Terminal_Create_Command, Result<Terminal_Create_Response>>
{
    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public Terminal_Create_Handler(IAppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<Result<Terminal_Create_Response>> Handle(
        Terminal_Create_Command request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        var exists = await _context.Terminals
            .AnyAsync(t => t.TenantId == tenantId && t.Name == request.Name, cancellationToken);
        if (exists)
            return Result<Terminal_Create_Response>.Failure($"A terminal named '{request.Name}' already exists.");

        var terminal = new Terminal
        {
            TenantId = tenantId,
            Name = request.Name.Trim(),
            Type = request.Type,
            Location = request.Location,
            PartnerName = request.PartnerName,
            EventStartDate = request.EventStartDate,
            EventEndDate = request.EventEndDate,
            IsActive = true
        };

        _context.Terminals.Add(terminal);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Terminal_Create_Response>.Success(new Terminal_Create_Response
        {
            Id = terminal.Id,
            Name = terminal.Name,
            Type = terminal.Type.ToString(),
            IsActive = terminal.IsActive
        });
    }
}
