using BoutiquePOS.Domain.Entities.Billing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BoutiquePOS.Infrastructure.Persistence.Configurations.Billing;

public class InvoiceSequenceConfiguration : IEntityTypeConfiguration<InvoiceSequence>
{
    public void Configure(EntityTypeBuilder<InvoiceSequence> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.TenantId).IsRequired();
        builder.Property(e => e.Prefix).IsRequired().HasMaxLength(10);
        builder.Property(e => e.CurrentNumber).IsRequired();

        // One sequence row per tenant — this unique index is what makes the
        // concurrency-safe "SELECT ... FOR UPDATE" increment in
        // InvoiceNumberGenerator correct and race-free.
        builder.HasIndex(e => e.TenantId).IsUnique();

        builder.ToTable("invoice_sequences");
    }
}
