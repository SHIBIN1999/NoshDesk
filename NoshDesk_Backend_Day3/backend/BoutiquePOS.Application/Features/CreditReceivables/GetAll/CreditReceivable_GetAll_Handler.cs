using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Enums;
using BoutiquePOS.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.CreditReceivables.GetAll;

public class CreditReceivable_GetAll_Handler
    : IRequestHandler<CreditReceivable_GetAll_Query, Result<List<CreditReceivable_GetAll_Response>>>
{
    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public CreditReceivable_GetAll_Handler(IAppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<Result<List<CreditReceivable_GetAll_Response>>> Handle(
        CreditReceivable_GetAll_Query request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;
        var now = DateTime.UtcNow;

        var query = _context.CreditReceivables
            .Include(c => c.Sale).ThenInclude(s => s.Terminal)
            .Include(c => c.Sale).ThenInclude(s => s.Invoice)
            .Where(c => c.TenantId == tenantId);

        if (request.OutstandingOnly)
            query = query.Where(c => c.Status != CreditReceivableStatus.Collected && c.Status != CreditReceivableStatus.WrittenOff);

        var receivables = await query.OrderBy(c => c.DueDate).ToListAsync(cancellationToken);

        var response = receivables.Select(c => new CreditReceivable_GetAll_Response
        {
            Id = c.Id,
            SaleId = c.SaleId,
            InvoiceNumber = c.Sale.Invoice?.InvoiceNumber ?? "—",
            CustomerReference = c.Sale.CustomerReference,
            TerminalName = c.Sale.Terminal?.Name ?? "—",
            SaleDate = c.CreatedAt,
            OriginalAmount = c.OriginalAmount,
            CollectedAmount = c.CollectedAmount,
            Balance = c.Balance,
            DueDate = c.DueDate,
            IsOverdue = c.DueDate.HasValue && c.DueDate.Value < now && c.Balance > 0,
            Status = c.Balance <= 0 ? "Collected" : (c.DueDate.HasValue && c.DueDate.Value < now ? "Overdue" : c.Status.ToString())
        }).ToList();

        return Result<List<CreditReceivable_GetAll_Response>>.Success(response);
    }
}
