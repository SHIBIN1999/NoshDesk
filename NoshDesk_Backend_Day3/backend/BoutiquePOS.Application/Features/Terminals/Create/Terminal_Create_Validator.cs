using FluentValidation;

namespace BoutiquePOS.Application.Features.Terminals.Create;

public class Terminal_Create_Validator : AbstractValidator<Terminal_Create_Command>
{
    public Terminal_Create_Validator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}
