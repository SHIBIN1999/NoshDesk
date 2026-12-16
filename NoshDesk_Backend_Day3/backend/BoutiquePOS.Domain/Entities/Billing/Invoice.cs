using BoutiquePOS.Domain.Common;

namespace BoutiquePOS.Domain.Entities.Billing;

/// <summary>
/// The generated invoice record for a completed Sale. Created together with
/// Sale, SaleItem, and Payment in CompleteSale_Handler's single atomic save.
/// </summary>
public class Invoice : TenantAwareEntity
{
    public Guid SaleId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateOnly InvoiceDate { get; set; }
    public decimal GrandTotal { get; set; } // snapshot

    public Sale Sale { get; set; } = null!;
}
