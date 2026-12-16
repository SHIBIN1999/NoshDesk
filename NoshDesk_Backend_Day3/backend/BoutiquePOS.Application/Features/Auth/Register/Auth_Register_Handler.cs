using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Entities;
using BoutiquePOS.Domain.Enums;
using BoutiquePOS.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.Auth.Register;

public class Auth_Register_Handler : IRequestHandler<Auth_Register_Command, Result<Auth_Register_Response>>
{
    private readonly IAppDbContext _context;
    private readonly IJwtService _jwtService;
    private readonly IPasswordHasher _passwordHasher;

    public Auth_Register_Handler(IAppDbContext context, IJwtService jwtService, IPasswordHasher passwordHasher)
    {
        _context = context;
        _jwtService = jwtService;
        _passwordHasher = passwordHasher;
    }

    public async Task<Result<Auth_Register_Response>> Handle(Auth_Register_Command request, CancellationToken cancellationToken)
    {
        var tenant = await _context.Tenants
            .FirstOrDefaultAsync(t => t.Slug == request.TenantSlug && t.IsActive, cancellationToken);

        if (tenant == null)
            return Result<Auth_Register_Response>.Failure("Tenant not found.");

        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email && u.TenantId == tenant.Id, cancellationToken);

        if (existingUser != null)
            return Result<Auth_Register_Response>.Failure("Email already registered.");

        var user = new User
        {
            TenantId = tenant.Id,
            Email = request.Email,
            FullName = request.FullName,
            PasswordHash = _passwordHasher.Hash(request.Password),
            Role = UserRole.Owner, // NoshDesk Day 1: BoutiqueOwner -> Owner
            IsActive = true
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync(cancellationToken);

        var token = _jwtService.GenerateToken(user.Id, user.Email, user.Role.ToString(), tenant.Id);

        return Result<Auth_Register_Response>.Success(new Auth_Register_Response
        {
            UserId = user.Id,
            Email = user.Email,
            Token = token,
            Role = user.Role.ToString()
        });
    }
}
