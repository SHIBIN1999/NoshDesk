using BoutiquePOS.Domain.Entities.Production;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BoutiquePOS.Infrastructure.Persistence.Configurations.Production;

public class PurchaseLotConfiguration : IEntityTypeConfiguration<PurchaseLot>
{
    public void Configure(EntityTypeBuilder<PurchaseLot> builder)
    {
        builder.ToTable("purchase_lots");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.InvoiceNumber).HasMaxLength(100);
        builder.Property(e => e.PaidBy).HasMaxLength(200);
        builder.Property(e => e.TaxAmount).HasColumnType("numeric(18,2)");
        builder.Property(e => e.DeliveryCharge).HasColumnType("numeric(18,2)");
        builder.Property(e => e.TotalAmount).HasColumnType("numeric(18,2)");

        builder.HasOne(e => e.Supplier)
               .WithMany()
               .HasForeignKey(e => e.SupplierId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(e => e.Items)
               .WithOne(i => i.PurchaseLot)
               .HasForeignKey(i => i.PurchaseLotId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(e => new { e.TenantId, e.PurchaseDate });
    }
}
