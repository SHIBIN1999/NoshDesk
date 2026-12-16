using BoutiquePOS.Domain.Entities.Returns;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BoutiquePOS.Infrastructure.Persistence.Configurations.Returns;

public class ExchangeTransactionConfiguration : IEntityTypeConfiguration<ExchangeTransaction>
{
    public void Configure(EntityTypeBuilder<ExchangeTransaction> entity)
    {
        entity.HasKey(e => e.Id);

        entity.Property(e => e.ReplacementUnitPrice).HasColumnType("numeric(18,2)");
        entity.Property(e => e.DifferenceAmount).HasColumnType("numeric(18,2)");

        entity.HasIndex(e => new { e.TenantId, e.SaleReturnId }).IsUnique();

        entity.HasOne(e => e.ReplacementProductVariant)
              .WithMany()
              .HasForeignKey(e => e.ReplacementProductVariantId)
              .OnDelete(DeleteBehavior.Restrict);
    }
}
