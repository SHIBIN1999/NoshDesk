using BoutiquePOS.Domain.Common;
using BoutiquePOS.Domain.Enums;

namespace BoutiquePOS.Domain.Entities.Returns;

/// <summary>
/// Records a refund issued against a SaleReturn.
/// One SaleReturn has at most one RefundTransaction (enforced in RecordRefund_Handler).
/// No external payment gateway integration in Phase 5.
/// Phase 5.
/// </summary>
public class RefundTransaction : TenantAwareEntity
{
    public Guid SaleReturnId { get; set; }

    /// <summary>
    /// Cash, UPI, or StoreCredit.
    /// Card refunds are not supported in Phase 5 — processed manually outside the system.
    /// </summary>
    public PaymentMode RefundMode { get; set; }

    public decimal RefundAmount { get; set; }

    /// <summary>Transaction/reference number for UPI refunds. Not required for Cash or StoreCredit.</summary>
    public string? ReferenceNumber { get; set; }

    public Guid ProcessedByUserId { get; set; }

    public DateTime RefundedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public SaleReturn SaleReturn { get; set; } = null!;
}
