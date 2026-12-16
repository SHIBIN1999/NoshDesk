using FluentValidation;

namespace BoutiquePOS.Application.Features.Users.Create;

public class User_Create_Validator : AbstractValidator<User_Create_Command>
{
    public User_Create_Validator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6);
    }
}
