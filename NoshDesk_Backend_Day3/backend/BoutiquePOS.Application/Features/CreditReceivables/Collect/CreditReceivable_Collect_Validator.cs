using FluentValidation;

namespace BoutiquePOS.Application.Features.CreditReceivables.Collect;

public class CreditReceivable_Collect_Validator : AbstractValidator<CreditReceivable_Collect_Command>
{
    public CreditReceivable_Collect_Validator()
    {
        RuleFor(x => x.CreditReceivableId).NotEmpty();
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("Collection amount must be greater than zero.");
    }
}
