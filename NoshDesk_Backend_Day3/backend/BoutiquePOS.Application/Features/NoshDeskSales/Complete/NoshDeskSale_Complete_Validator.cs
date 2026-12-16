using BoutiquePOS.Domain.Enums;
using FluentValidation;

namespace BoutiquePOS.Application.Features.NoshDeskSales.Complete;

public class NoshDeskSale_Complete_Validator : AbstractValidator<NoshDeskSale_Complete_Command>
{
    public NoshDeskSale_Complete_Validator()
    {
        RuleFor(x => x.TerminalId).NotEmpty();
        RuleFor(x => x.Items).NotEmpty().WithMessage("At least one item is required.");
        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ProductId).NotEmpty();
            item.RuleFor(i => i.Quantity).GreaterThan(0).WithMessage("Quantity must be greater than zero.");
            item.RuleFor(i => i.LineDiscountAmount).GreaterThanOrEqualTo(0);
        });
        RuleFor(x => x.DeliveryCharge).GreaterThanOrEqualTo(0);
        RuleFor(x => x.ExtraCharge).GreaterThanOrEqualTo(0);

        When(x => x.SaleMode == SaleMode.Credit, () =>
        {
            RuleFor(x => x.CustomerReference).NotEmpty().WithMessage("Customer name/phone is required for a credit sale.");
            RuleFor(x => x.CreditDays).NotNull().GreaterThan(0).WithMessage("Credit days must be specified and greater than zero.");
            RuleFor(x => x.Payments).Empty().WithMessage("A credit sale cannot also take a Paid Now payment for the outstanding amount.");
        });

        When(x => x.SaleMode == SaleMode.PaidNow, () =>
        {
            RuleFor(x => x.Payments).NotEmpty().WithMessage("At least one payment is required for a Paid Now sale.");
        });
    }
}
