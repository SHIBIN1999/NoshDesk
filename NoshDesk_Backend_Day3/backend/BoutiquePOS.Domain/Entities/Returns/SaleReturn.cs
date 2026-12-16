using BoutiquePOS.Domain.Common;
using BoutiquePOS.Domain.Enums;

namespace BoutiquePOS.Domain.Entities.Returns;

/// <summary>
/// Header record for a post-sale return transaction.
/// Always linked to a completed Sale — never modifies the original Sale or SaleItem records.
/// One SaleReturn can contain multiple SaleReturnItems (partial or full return).
/// Phase 5.
/// </summary>
public class SaleReturn : TenantAwareEntity
{
    /// <summary>The completed sale being returned against. Immutable after creation.</summary>
    public Guid OriginalSaleId { get; set; }

    public DateTime ReturnDate { get; set; } = DateTime.UtcNow;

    public string ReturnReason { get; set; } = string.Empty;

    public ReturnStatus Status { get; set; } = ReturnStatus.Pending;

    /// <summary>Total refundable amount calculated from SaleReturnItems (sum of returnQty × unitPrice).</summary>
    public decimal TotalRefundableAmount { get; set; }

    public Guid ProcessedByUserId { get; set; }

    public string? Notes { get; set; }

    // Navigation
    public Billing.Sale OriginalSale { get; set; } = null!;
    public ICollection<SaleReturnItem> Items { get; set; } = new List<SaleReturnItem>();
    public RefundTransaction? RefundTransaction { get; set; }
    public ExchangeTransaction? ExchangeTransaction { get; set; }
}
