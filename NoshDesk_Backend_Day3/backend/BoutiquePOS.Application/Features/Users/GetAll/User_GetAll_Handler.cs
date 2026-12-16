using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.Users.GetAll;

/// <summary>NoshDesk Day 1 — "Business Setup -> Team" screen: list users and roles.</summary>
public class User_GetAll_Handler : IRequestHandler<User_GetAll_Query, Result<List<User_GetAll_Response>>>
{
    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public User_GetAll_Handler(IAppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<Result<List<User_GetAll_Response>>> Handle(
        User_GetAll_Query request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        var query = _context.Users.Where(u => u.TenantId == tenantId);
        if (request.IsActive.HasValue)
            query = query.Where(u => u.IsActive == request.IsActive.Value);

        var users = await query
            .OrderBy(u => u.Role)
            .ThenBy(u => u.FullName)
            .Select(u => new
            {
                u.Id,
                u.FullName,
                u.Email,
                u.Role,
                u.IsActive,
                u.PrimaryTerminalId,
                PrimaryTerminalName = u.PrimaryTerminal != null ? u.PrimaryTerminal.Name : null,
                HasPin = u.PinHash != null,
                u.CreatedAt
            })
            .ToListAsync(cancellationToken);

        var response = users.Select(u => new User_GetAll_Response
        {
            Id = u.Id,
            FullName = u.FullName,
            Email = u.Email,
            Role = u.Role.ToString(),
            IsActive = u.IsActive,
            PrimaryTerminalId = u.PrimaryTerminalId,
            PrimaryTerminalName = u.PrimaryTerminalName,
            HasPin = u.HasPin,
            CreatedAt = u.CreatedAt
        }).ToList();

        return Result<List<User_GetAll_Response>>.Success(response);
    }
}
