using BoutiquePOS.Domain.Common;

namespace BoutiquePOS.Domain.Entities.Billing;

/// <summary>
/// One row per tenant — the durable counter used to generate sequential,
/// gap-free invoice numbers (e.g. INV-000001). Unlike Payment/PaymentSplit,
/// this entity IS wired to the database in this module (not deferred to 3.7),
/// because generating a real, concurrency-safe number requires a persisted
/// counter — there's no meaningful way to "preview" this without a database.
/// </summary>
public class InvoiceSequence : TenantAwareEntity
{
    public string Prefix { get; set; } = "INV";
    public int CurrentNumber { get; set; } = 0;
}
