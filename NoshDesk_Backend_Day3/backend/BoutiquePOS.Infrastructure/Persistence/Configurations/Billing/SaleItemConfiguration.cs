using BoutiquePOS.Domain.Entities.Billing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BoutiquePOS.Infrastructure.Persistence.Configurations.Billing;

public class SaleItemConfiguration : IEntityTypeConfiguration<SaleItem>
{
    public void Configure(EntityTypeBuilder<SaleItem> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.UnitPrice).HasColumnType("numeric(18,2)");
        builder.Property(e => e.LineDiscountValue).HasColumnType("numeric(18,2)");
        builder.Property(e => e.LineDiscountAmount).HasColumnType("numeric(18,2)");
        builder.Property(e => e.GstRate).HasColumnType("numeric(5,2)");
        builder.Property(e => e.TaxableAmount).HasColumnType("numeric(18,2)");
        builder.Property(e => e.GstAmount).HasColumnType("numeric(18,2)");
        builder.Property(e => e.LineTotal).HasColumnType("numeric(18,2)");

        builder.HasOne(e => e.ProductVariant)
               .WithMany()
               .HasForeignKey(e => e.ProductVariantId)
               .IsRequired(false)
               .OnDelete(DeleteBehavior.Restrict);

        // ── NoshDesk Day 3 additions ─────────────────────────────────────────
        // ProductId added alongside ProductVariantId (now optional) so a NoshDesk sale line
        // (which sells a Product, not a boutique variant) has something to reference — see
        // SaleItem.cs doc comment.
        builder.HasOne(e => e.Product)
               .WithMany()
               .HasForeignKey(e => e.ProductId)
               .IsRequired(false)
               .OnDelete(DeleteBehavior.Restrict);

        // ── NoshDesk Day 1 additions ────────────────────────────────────────
        builder.Property(e => e.CostSnapshot).HasColumnType("numeric(18,4)");

        builder.ToTable("sale_items");
    }
}
