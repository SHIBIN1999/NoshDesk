using BoutiquePOS.Domain.Common;
using BoutiquePOS.Domain.Entities.Catalog;

namespace BoutiquePOS.Domain.Entities.Returns;

/// <summary>
/// Records the replacement item issued during an exchange.
/// Always paired with a SaleReturn (the original item return side of the exchange).
/// Phase 5.
/// </summary>
public class ExchangeTransaction : TenantAwareEntity
{
    public Guid SaleReturnId { get; set; }

    /// <summary>The variant the customer is receiving as replacement.</summary>
    public Guid ReplacementProductVariantId { get; set; }

    public int ReplacementQuantity { get; set; }

    /// <summary>Snapshot of the replacement variant's current SellingPrice at exchange time.</summary>
    public decimal ReplacementUnitPrice { get; set; }

    /// <summary>
    /// Net difference: ReplacementValue − ReturnedValue.
    /// Positive = customer owes the store more.
    /// Negative = store owes the customer a refund.
    /// Zero = even exchange.
    /// </summary>
    public decimal DifferenceAmount { get; set; }

    public Guid ProcessedByUserId { get; set; }

    // Navigation
    public SaleReturn SaleReturn { get; set; } = null!;
    public ProductVariant ReplacementProductVariant { get; set; } = null!;
}
