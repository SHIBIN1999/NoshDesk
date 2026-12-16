using BoutiquePOS.Application.Common;
using BoutiquePOS.Domain.Entities.Returns;
using BoutiquePOS.Domain.Enums;
using BoutiquePOS.Domain.Interfaces;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BoutiquePOS.Application.Features.Returns.RecordRefund;

// ── Input shape ───────────────────────────────────────────────────────────────

public class RecordRefund_Command : IRequest<Result<RecordRefund_Response>>
{
    public Guid SaleReturnId { get; set; }
    public PaymentMode RefundMode { get; set; }
    public decimal RefundAmount { get; set; }

    /// <summary>Required for UPI refunds only.</summary>
    public string? ReferenceNumber { get; set; }
}

// ── Response shape ────────────────────────────────────────────────────────────

public class RecordRefund_Response
{
    public Guid RefundTransactionId { get; set; }
    public Guid SaleReturnId { get; set; }
    public PaymentMode RefundMode { get; set; }
    public decimal RefundAmount { get; set; }
    public string? ReferenceNumber { get; set; }
    public DateTime RefundedAt { get; set; }
    public ReturnStatus UpdatedStatus { get; set; }
}

// ── Validator ─────────────────────────────────────────────────────────────────

public class RecordRefund_Validator : AbstractValidator<RecordRefund_Command>
{
    public RecordRefund_Validator()
    {
        RuleFor(x => x.SaleReturnId).NotEmpty();
        RuleFor(x => x.RefundAmount).GreaterThan(0).WithMessage("Refund amount must be greater than zero.");

        RuleFor(x => x.RefundMode)
            .Must(m => m == PaymentMode.Cash || m == PaymentMode.UPI || m == PaymentMode.StoreCredit)
            .WithMessage("Refund mode must be Cash, UPI, or StoreCredit.");

        // UPI requires a reference number
        RuleFor(x => x.ReferenceNumber)
            .NotEmpty()
            .WithMessage("Reference number is required for UPI refunds.")
            .When(x => x.RefundMode == PaymentMode.UPI);

        RuleFor(x => x.ReferenceNumber)
            .MaximumLength(200)
            .When(x => x.ReferenceNumber != null);
    }
}

// ── Handler ───────────────────────────────────────────────────────────────────

public class RecordRefund_Handler : IRequestHandler<RecordRefund_Command, Result<RecordRefund_Response>>
{
    private readonly IAppDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserContext _currentUserContext;

    public RecordRefund_Handler(
        IAppDbContext context,
        ITenantContext tenantContext,
        ICurrentUserContext currentUserContext)
    {
        _context = context;
        _tenantContext = tenantContext;
        _currentUserContext = currentUserContext;
    }

    public async Task<Result<RecordRefund_Response>> Handle(
        RecordRefund_Command request,
        CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.TenantId;
        var userId   = _currentUserContext.UserId;

        // 1. Load SaleReturn with its existing RefundTransaction (if any)
        var saleReturn = await _context.SaleReturns
            .Include(r => r.RefundTransaction)
            .FirstOrDefaultAsync(r => r.Id == request.SaleReturnId
                                   && r.TenantId == tenantId,
                                 cancellationToken);

        if (saleReturn is null)
            return Result<RecordRefund_Response>.Failure("Return record not found.");

        // 2. Guard: only one refund per return
        if (saleReturn.RefundTransaction is not null)
            return Result<RecordRefund_Response>.Failure(
                "A refund has already been recorded for this return. Duplicate refunds are not permitted.");

        // 3. Guard: refund amount must not exceed the return's refundable amount
        if (request.RefundAmount > saleReturn.TotalRefundableAmount)
            return Result<RecordRefund_Response>.Failure(
                $"Refund amount ({request.RefundAmount:C}) cannot exceed the return's refundable amount " +
                $"({saleReturn.TotalRefundableAmount:C}).");

        // 4. Create RefundTransaction
        var refundTx = new RefundTransaction
        {
            TenantId          = tenantId,
            SaleReturnId      = saleReturn.Id,
            RefundMode        = request.RefundMode,
            RefundAmount      = request.RefundAmount,
            ReferenceNumber   = request.ReferenceNumber?.Trim(),
            ProcessedByUserId = userId,
            RefundedAt        = DateTime.UtcNow
        };
        _context.RefundTransactions.Add(refundTx);

        // 5. Update SaleReturn status to Refunded
        saleReturn.Status    = ReturnStatus.Refunded;
        saleReturn.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return Result<RecordRefund_Response>.Success(new RecordRefund_Response
        {
            RefundTransactionId = refundTx.Id,
            SaleReturnId        = saleReturn.Id,
            RefundMode          = refundTx.RefundMode,
            RefundAmount        = refundTx.RefundAmount,
            ReferenceNumber     = refundTx.ReferenceNumber,
            RefundedAt          = refundTx.RefundedAt,
            UpdatedStatus       = saleReturn.Status
        });
    }
}
