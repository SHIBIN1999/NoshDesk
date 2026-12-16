using FluentValidation;

namespace BoutiquePOS.Application.Features.Recipes.Upsert;

public class Recipe_Upsert_Validator : AbstractValidator<Recipe_Upsert_Command>
{
    public Recipe_Upsert_Validator()
    {
        RuleFor(x => x.ProductId).NotEmpty();
        RuleFor(x => x.StandardYield).GreaterThan(0)
            .WithMessage("Standard yield must be greater than zero.");
        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.RawMaterialId).NotEmpty();
            item.RuleFor(i => i.QuantityRequired).GreaterThan(0);
            item.RuleFor(i => i.Unit).NotEmpty().MaximumLength(20);
        });
    }
}
