using FluentValidation;

namespace BoutiquePOS.Application.Features.StockAllocations.Waste;

public class StockAllocation_Waste_Validator : AbstractValidator<StockAllocation_Waste_Command>
{
    public StockAllocation_Waste_Validator()
    {
        RuleFor(x => x.StockAllocationLineId).NotEmpty();
        RuleFor(x => x.Quantity).GreaterThan(0);
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(500);
    }
}
