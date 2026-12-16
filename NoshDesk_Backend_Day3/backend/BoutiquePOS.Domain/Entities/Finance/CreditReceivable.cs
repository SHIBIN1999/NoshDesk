using BoutiquePOS.Domain.Common;
using BoutiquePOS.Domain.Entities.Billing;
using BoutiquePOS.Domain.Entities.Customer;
using BoutiquePOS.Domain.Enums;

namespace BoutiquePOS.Domain.Entities.Finance;

/// <summary>
/// Tracks amount owed on a Sale made with SaleMode = Credit. One row per credit Sale.
/// Full collection-recording/overdue/write-off workflow is Day 2/3; Day 1 provides the schema
/// so a Sale can be recorded as Credit and its balance tracked from the start.
/// </summary>
public class CreditReceivable : TenantAwareEntity
{
    public Guid SaleId { get; set; }
    public Sale Sale { get; set; } = null!;

    public Guid? CustomerId { get; set; }
    public BoutiquePOS.Domain.Entities.Customer.Customer? Customer { get; set; }

    public decimal OriginalAmount { get; set; }
    public decimal CollectedAmount { get; set; }

    /// <summary>OriginalAmount - CollectedAmount - WrittenOffAmount. Stored (not computed) so a
    /// collection UI can update it directly without recomputing the whole chain each time.</summary>
    public decimal Balance { get; set; }

    public DateTime? DueDate { get; set; }

    public CreditReceivableStatus Status { get; set; } = CreditReceivableStatus.Open;

    public decimal WrittenOffAmount { get; set; }
    public string? WriteOffReason { get; set; }
}
