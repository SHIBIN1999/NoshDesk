using FluentValidation;

namespace BoutiquePOS.Application.Features.RawMaterials.Waste;

public class RawMaterial_Waste_Validator : AbstractValidator<RawMaterial_Waste_Command>
{
    public RawMaterial_Waste_Validator()
    {
        RuleFor(x => x.RawMaterialId).NotEmpty();
        RuleFor(x => x.Quantity).GreaterThan(0);
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(500);
    }
}
