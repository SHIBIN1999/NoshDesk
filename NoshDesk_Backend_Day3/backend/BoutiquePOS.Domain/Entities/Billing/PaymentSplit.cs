using BoutiquePOS.Domain.Common;
using BoutiquePOS.Domain.Enums;

namespace BoutiquePOS.Domain.Entities.Billing;

/// <summary>
/// One row per payment mode used to settle a Sale. A single-mode payment has
/// exactly one row; a split payment (e.g. part Cash, part UPI) has multiple rows
/// that must sum to the Payment's TotalAmount — enforced by PaymentValidator.
/// NOTE: Not yet registered in BoutiqueDbContext — see Payment.cs note.
/// </summary>
public class PaymentSplit : TenantAwareEntity
{
    public Guid PaymentId { get; set; }
    public PaymentMode PaymentMode { get; set; }
    public decimal Amount { get; set; }

    /// <summary>Transaction/reference number for UPI or Card payments. Not required for Cash.</summary>
    public string? ReferenceNumber { get; set; }

    public Payment Payment { get; set; } = null!;
}
