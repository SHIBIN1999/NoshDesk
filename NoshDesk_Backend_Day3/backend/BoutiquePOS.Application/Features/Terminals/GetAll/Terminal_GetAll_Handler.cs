using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.Terminals.GetAll;

public class Terminal_GetAll_Handler : IRequestHandler<Terminal_GetAll_Query, Result<List<Terminal_GetAll_Response>>>
{
    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public Terminal_GetAll_Handler(IAppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<Result<List<Terminal_GetAll_Response>>> Handle(
        Terminal_GetAll_Query request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        var query = _context.Terminals.Where(t => t.TenantId == tenantId);
        if (request.IsActive.HasValue)
            query = query.Where(t => t.IsActive == request.IsActive.Value);

        var terminals = await query
            .OrderBy(t => t.Type == Domain.Enums.TerminalType.CentralWarehouse ? 0 : 1)
            .ThenBy(t => t.Name)
            .Select(t => new Terminal_GetAll_Response
            {
                Id = t.Id,
                Name = t.Name,
                Type = t.Type.ToString(),
                Location = t.Location,
                PartnerName = t.PartnerName,
                EventStartDate = t.EventStartDate,
                EventEndDate = t.EventEndDate,
                IsActive = t.IsActive,
                CreatedAt = t.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return Result<List<Terminal_GetAll_Response>>.Success(terminals);
    }
}
