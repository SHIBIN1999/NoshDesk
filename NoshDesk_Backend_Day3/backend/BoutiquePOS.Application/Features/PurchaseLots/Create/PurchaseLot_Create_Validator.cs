using FluentValidation;

namespace BoutiquePOS.Application.Features.PurchaseLots.Create;

public class PurchaseLot_Create_Validator : AbstractValidator<PurchaseLot_Create_Command>
{
    public PurchaseLot_Create_Validator()
    {
        RuleFor(x => x.SupplierId).NotEmpty().WithMessage("Vendor / supplier is required.");
        RuleFor(x => x.PurchaseDate).NotEmpty();
        RuleFor(x => x.TaxAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.DeliveryCharge).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Items).NotEmpty().WithMessage("At least one raw-material line is required.");
        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.RawMaterialId).NotEmpty();
            item.RuleFor(i => i.Quantity).GreaterThan(0).WithMessage("Quantity must be greater than zero.");
            item.RuleFor(i => i.Unit).NotEmpty().MaximumLength(20);
            item.RuleFor(i => i.LineAmount).GreaterThanOrEqualTo(0);
        });
    }
}
