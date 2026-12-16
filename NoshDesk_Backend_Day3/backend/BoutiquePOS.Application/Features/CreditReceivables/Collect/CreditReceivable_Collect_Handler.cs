using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Enums;
using BoutiquePOS.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.CreditReceivables.Collect;

public class CreditReceivable_Collect_Handler
    : IRequestHandler<CreditReceivable_Collect_Command, Result<CreditReceivable_Collect_Response>>
{
    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public CreditReceivable_Collect_Handler(IAppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<Result<CreditReceivable_Collect_Response>> Handle(
        CreditReceivable_Collect_Command request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;

        var receivable = await _context.CreditReceivables
            .FirstOrDefaultAsync(c => c.Id == request.CreditReceivableId && c.TenantId == tenantId, cancellationToken);
        if (receivable is null)
            return Result<CreditReceivable_Collect_Response>.Failure("Credit receivable not found.");

        if (receivable.Balance <= 0)
            return Result<CreditReceivable_Collect_Response>.Failure("This credit has already been fully collected.");

        if (request.Amount > receivable.Balance)
            return Result<CreditReceivable_Collect_Response>.Failure(
                $"Collection amount (₹{request.Amount}) exceeds the outstanding balance (₹{receivable.Balance}).");

        receivable.CollectedAmount += request.Amount;
        receivable.Balance -= request.Amount;
        receivable.Status = receivable.Balance <= 0
            ? CreditReceivableStatus.Collected
            : CreditReceivableStatus.PartiallyCollected;

        await _context.SaveChangesAsync(cancellationToken);

        return Result<CreditReceivable_Collect_Response>.Success(new CreditReceivable_Collect_Response
        {
            Id = receivable.Id,
            OriginalAmount = receivable.OriginalAmount,
            CollectedAmount = receivable.CollectedAmount,
            Balance = receivable.Balance,
            Status = receivable.Status.ToString()
        });
    }
}
