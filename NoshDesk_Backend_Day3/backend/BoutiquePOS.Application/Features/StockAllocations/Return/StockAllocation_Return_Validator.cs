using FluentValidation;

namespace BoutiquePOS.Application.Features.StockAllocations.Return;

public class StockAllocation_Return_Validator : AbstractValidator<StockAllocation_Return_Command>
{
    public StockAllocation_Return_Validator()
    {
        RuleFor(x => x.StockAllocationLineId).NotEmpty();
        RuleFor(x => x.Quantity).GreaterThan(0);
    }
}
