using BoutiquePOS.Domain.Entities.Returns;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BoutiquePOS.Infrastructure.Persistence.Configurations.Returns;

public class SaleReturnItemConfiguration : IEntityTypeConfiguration<SaleReturnItem>
{
    public void Configure(EntityTypeBuilder<SaleReturnItem> entity)
    {
        entity.HasKey(e => e.Id);

        entity.Property(e => e.UnitPrice).HasColumnType("numeric(18,2)");
        entity.Property(e => e.LineTotal).HasColumnType("numeric(18,2)");

        entity.HasIndex(e => new { e.TenantId, e.SaleReturnId });

        entity.HasOne(e => e.OriginalSaleItem)
              .WithMany()
              .HasForeignKey(e => e.OriginalSaleItemId)
              .OnDelete(DeleteBehavior.Restrict);
    }
}
