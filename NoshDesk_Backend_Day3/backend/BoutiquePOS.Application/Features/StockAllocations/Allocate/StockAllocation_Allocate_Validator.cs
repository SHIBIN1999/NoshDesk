using FluentValidation;

namespace BoutiquePOS.Application.Features.StockAllocations.Allocate;

public class StockAllocation_Allocate_Validator : AbstractValidator<StockAllocation_Allocate_Command>
{
    public StockAllocation_Allocate_Validator()
    {
        RuleFor(x => x.TerminalId).NotEmpty();
        RuleFor(x => x.ProductionBatchId).NotEmpty();
        RuleFor(x => x.Quantity).GreaterThan(0);
    }
}
