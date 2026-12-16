using FluentValidation;

namespace BoutiquePOS.Application.Features.Auth.Register;

public class Auth_Register_Validator : AbstractValidator<Auth_Register_Command>
{
    public Auth_Register_Validator()
    {
        RuleFor(x => x.FullName).NotEmpty().WithMessage("Full name is required.");
        RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("Valid email is required.");
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6).WithMessage("Password must be at least 6 characters.");
        RuleFor(x => x.TenantSlug).NotEmpty().WithMessage("Tenant slug is required.");
    }
}
