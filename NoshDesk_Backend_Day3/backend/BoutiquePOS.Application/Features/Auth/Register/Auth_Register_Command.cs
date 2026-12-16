using BoutiquePOS.Application.Common;
using MediatR;

namespace BoutiquePOS.Application.Features.Auth.Register;

public class Auth_Register_Command : IRequest<Result<Auth_Register_Response>>
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string TenantSlug { get; set; } = string.Empty;
}
