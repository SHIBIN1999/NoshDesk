using BoutiquePOS.Domain.Enums;
using FluentValidation;

namespace BoutiquePOS.Application.Features.Expenses.Create;

public class Expense_Create_Validator : AbstractValidator<Expense_Create_Command>
{
    public Expense_Create_Validator()
    {
        RuleFor(x => x.Category).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("Amount must be greater than zero.");
        When(x => x.Scope == ExpenseScope.Terminal, () =>
        {
            RuleFor(x => x.TerminalId).NotNull().WithMessage("Terminal is required for a terminal-scoped expense.");
        });
    }
}
