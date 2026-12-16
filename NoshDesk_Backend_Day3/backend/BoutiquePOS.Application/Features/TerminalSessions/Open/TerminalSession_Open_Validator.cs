using FluentValidation;

namespace BoutiquePOS.Application.Features.TerminalSessions.Open;

public class TerminalSession_Open_Validator : AbstractValidator<TerminalSession_Open_Command>
{
    public TerminalSession_Open_Validator()
    {
        RuleFor(x => x.TerminalId).NotEmpty();
        RuleFor(x => x.OpeningFloat).GreaterThanOrEqualTo(0).WithMessage("Opening float cannot be negative.");
    }
}
