using FluentValidation;

namespace BoutiquePOS.Application.Features.RawMaterials.Create;

public class RawMaterial_Create_Validator : AbstractValidator<RawMaterial_Create_Command>
{
    public RawMaterial_Create_Validator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Unit).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Category).MaximumLength(100);
        RuleFor(x => x.ReorderLevel).GreaterThanOrEqualTo(0);
    }
}
