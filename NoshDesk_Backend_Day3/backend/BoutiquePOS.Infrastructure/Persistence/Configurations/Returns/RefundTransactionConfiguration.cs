using BoutiquePOS.Domain.Entities.Returns;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BoutiquePOS.Infrastructure.Persistence.Configurations.Returns;

public class RefundTransactionConfiguration : IEntityTypeConfiguration<RefundTransaction>
{
    public void Configure(EntityTypeBuilder<RefundTransaction> entity)
    {
        entity.HasKey(e => e.Id);

        entity.Property(e => e.RefundAmount).HasColumnType("numeric(18,2)");
        entity.Property(e => e.RefundMode).HasConversion<string>().HasMaxLength(20);
        entity.Property(e => e.ReferenceNumber).HasMaxLength(200);

        // Each SaleReturn can have at most one RefundTransaction
        entity.HasIndex(e => e.SaleReturnId).IsUnique();
        entity.HasIndex(e => new { e.TenantId, e.RefundedAt });
    }
}
