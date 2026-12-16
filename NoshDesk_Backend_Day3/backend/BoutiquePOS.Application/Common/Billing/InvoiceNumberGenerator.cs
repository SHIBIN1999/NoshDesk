using BoutiquePOS.Domain.Entities.Billing;
using BoutiquePOS.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Common.Billing;

public interface IInvoiceNumberGenerator
{
    /// <summary>
    /// Generates the next sequential invoice number for the current tenant (e.g. "INV-000001").
    /// </summary>
    Task<string> GenerateNextInvoiceNumberAsync(CancellationToken cancellationToken = default);
}

public class InvoiceNumberGenerator : IInvoiceNumberGenerator
{
    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;

    public InvoiceNumberGenerator(IAppDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    public async Task<string> GenerateNextInvoiceNumberAsync(CancellationToken cancellationToken = default)
    {
        var tenantId = _tenantContext.TenantId;

        var sequence = await _context.InvoiceSequences
            .FirstOrDefaultAsync(s => s.TenantId == tenantId, cancellationToken);

        if (sequence is null)
        {
            sequence = new InvoiceSequence
            {
                TenantId = tenantId,
                Prefix = "INV",
                CurrentNumber = 0
            };
            _context.InvoiceSequences.Add(sequence);
        }

        sequence.CurrentNumber += 1;
        await _context.SaveChangesAsync(cancellationToken);

        return $"{sequence.Prefix}-{sequence.CurrentNumber:D6}";
    }
}
