using BoutiquePOS.Domain.Entities.Billing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BoutiquePOS.Infrastructure.Persistence.Configurations.Billing;

public class SaleConfiguration : IEntityTypeConfiguration<Sale>
{
    public void Configure(EntityTypeBuilder<Sale> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.CustomerReference).HasMaxLength(200);
        builder.Property(e => e.SubTotal).HasColumnType("numeric(18,2)");
        builder.Property(e => e.ItemDiscountTotal).HasColumnType("numeric(18,2)");
        builder.Property(e => e.InvoiceDiscountValue).HasColumnType("numeric(18,2)");
        builder.Property(e => e.InvoiceDiscountAmount).HasColumnType("numeric(18,2)");
        builder.Property(e => e.TaxableTotal).HasColumnType("numeric(18,2)");
        builder.Property(e => e.GstTotal).HasColumnType("numeric(18,2)");
        builder.Property(e => e.GrandTotal).HasColumnType("numeric(18,2)");

        // Phase 4 — optional Customer FK (nullable, no cascade delete)
        builder.HasOne(e => e.Customer)
               .WithMany(c => c.Sales)
               .HasForeignKey(e => e.CustomerId)
               .IsRequired(false)
               .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(e => e.Items)
               .WithOne(i => i.Sale)
               .HasForeignKey(i => i.SaleId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(e => new { e.TenantId, e.CreatedAt });
        builder.HasIndex(e => new { e.TenantId, e.CustomerId });

        // ── NoshDesk Day 1 additions ────────────────────────────────────────
        builder.Property(e => e.SaleMode).HasConversion<string>().HasMaxLength(20);
        builder.Property(e => e.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(e => e.DeliveryCharge).HasColumnType("numeric(18,2)");
        builder.Property(e => e.ExtraCharge).HasColumnType("numeric(18,2)");

        builder.HasOne(e => e.Terminal)
               .WithMany()
               .HasForeignKey(e => e.TerminalId)
               .IsRequired(false)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => new { e.TenantId, e.TerminalId });

        builder.ToTable("sales");
    }
}
