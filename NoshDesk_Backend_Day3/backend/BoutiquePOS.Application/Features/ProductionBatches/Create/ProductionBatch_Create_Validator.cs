using FluentValidation;

namespace BoutiquePOS.Application.Features.ProductionBatches.Create;

public class ProductionBatch_Create_Validator : AbstractValidator<ProductionBatch_Create_Command>
{
    public ProductionBatch_Create_Validator()
    {
        RuleFor(x => x.ProductId).NotEmpty();
        RuleFor(x => x.ActualYield).GreaterThan(0).WithMessage("Actual yield must be greater than zero.");
        RuleFor(x => x.ManufactureDate).NotEmpty();
        RuleFor(x => x.ManualUnitCost)
            .NotNull().GreaterThanOrEqualTo(0)
            .When(x => !x.UseRecipe)
            .WithMessage("Manual unit cost is required and cannot be negative when not using a recipe.");
    }
}
