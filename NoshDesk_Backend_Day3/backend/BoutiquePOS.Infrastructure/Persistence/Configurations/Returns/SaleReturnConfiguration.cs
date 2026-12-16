using BoutiquePOS.Domain.Entities.Returns;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BoutiquePOS.Infrastructure.Persistence.Configurations.Returns;

public class SaleReturnConfiguration : IEntityTypeConfiguration<SaleReturn>
{
    public void Configure(EntityTypeBuilder<SaleReturn> entity)
    {
        entity.HasKey(e => e.Id);

        entity.Property(e => e.ReturnReason).IsRequired().HasMaxLength(500);
        entity.Property(e => e.Notes).HasMaxLength(1000);
        entity.Property(e => e.TotalRefundableAmount).HasColumnType("numeric(18,2)");
        entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(20);

        // Tenant-scoped index for history queries
        entity.HasIndex(e => new { e.TenantId, e.ReturnDate });
        entity.HasIndex(e => new { e.TenantId, e.OriginalSaleId });

        entity.HasOne(e => e.OriginalSale)
              .WithMany()
              .HasForeignKey(e => e.OriginalSaleId)
              .OnDelete(DeleteBehavior.Restrict);

        entity.HasMany(e => e.Items)
              .WithOne(i => i.SaleReturn)
              .HasForeignKey(i => i.SaleReturnId)
              .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(e => e.RefundTransaction)
              .WithOne(r => r.SaleReturn)
              .HasForeignKey<RefundTransaction>(r => r.SaleReturnId)
              .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(e => e.ExchangeTransaction)
              .WithOne(x => x.SaleReturn)
              .HasForeignKey<ExchangeTransaction>(x => x.SaleReturnId)
              .OnDelete(DeleteBehavior.Cascade);
    }
}
