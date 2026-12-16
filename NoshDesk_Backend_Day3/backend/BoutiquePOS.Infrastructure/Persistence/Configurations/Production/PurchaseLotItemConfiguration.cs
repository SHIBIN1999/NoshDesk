using BoutiquePOS.Domain.Entities.Production;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BoutiquePOS.Infrastructure.Persistence.Configurations.Production;

public class PurchaseLotItemConfiguration : IEntityTypeConfiguration<PurchaseLotItem>
{
    public void Configure(EntityTypeBuilder<PurchaseLotItem> builder)
    {
        builder.ToTable("purchase_lot_items");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Unit).IsRequired().HasMaxLength(20);
        foreach (var money in new[]
        {
            nameof(PurchaseLotItem.Quantity), nameof(PurchaseLotItem.LineAmount),
            nameof(PurchaseLotItem.BaseUnitCost), nameof(PurchaseLotItem.AllocatedTax),
            nameof(PurchaseLotItem.AllocatedDelivery), nameof(PurchaseLotItem.LandedUnitCost),
            nameof(PurchaseLotItem.QuantityRemaining)
        })
        {
            builder.Property(money).HasColumnType("numeric(18,4)");
        }

        builder.HasOne(e => e.RawMaterial)
               .WithMany(r => r.PurchaseLotItems)
               .HasForeignKey(e => e.RawMaterialId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => new { e.TenantId, e.RawMaterialId });
    }
}
