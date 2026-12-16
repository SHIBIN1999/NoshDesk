using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Entities;
using BoutiquePOS.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.Users.Create;

/// <summary>NoshDesk Day 1 — "Business Setup -> Team -> Add" (invite a Board/Owner/Manager/
/// Salesperson user into the current tenant). PIN issuance is a Day 3 concern.</summary>
public class User_Create_Handler : IRequestHandler<User_Create_Command, Result<User_Create_Response>>
{
    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly IPasswordHasher _passwordHasher;

    public User_Create_Handler(IAppDbContext context, ITenantContext tenantContext, IPasswordHasher passwordHasher)
    {
        _context = context;
        _tenantContext = tenantContext;
        _passwordHasher = passwordHasher;
    }

    public async Task<Result<User_Create_Response>> Handle(
        User_Create_Command request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        var exists = await _context.Users
            .AnyAsync(u => u.TenantId == tenantId && u.Email == request.Email, cancellationToken);
        if (exists)
            return Result<User_Create_Response>.Failure($"A user with email '{request.Email}' already exists.");

        var user = new User
        {
            TenantId = tenantId,
            FullName = request.FullName.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            PasswordHash = _passwordHasher.Hash(request.Password),
            Role = request.Role,
            PrimaryTerminalId = request.PrimaryTerminalId,
            IsActive = true
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<User_Create_Response>.Success(new User_Create_Response
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role.ToString()
        });
    }
}
