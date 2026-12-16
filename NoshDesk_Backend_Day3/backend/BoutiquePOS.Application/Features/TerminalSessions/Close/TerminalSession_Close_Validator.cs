using FluentValidation;

namespace BoutiquePOS.Application.Features.TerminalSessions.Close;

public class TerminalSession_Close_Validator : AbstractValidator<TerminalSession_Close_Command>
{
    public TerminalSession_Close_Validator()
    {
        RuleFor(x => x.TerminalSessionId).NotEmpty();
        RuleFor(x => x.CountedCash).GreaterThanOrEqualTo(0);
        // Mandatory note when counted differs from expected is enforced in the handler,
        // since it needs ExpectedCash (computed server-side) to compare against — a
        // FluentValidation rule here can't see that without an extra DB round-trip.
    }
}
