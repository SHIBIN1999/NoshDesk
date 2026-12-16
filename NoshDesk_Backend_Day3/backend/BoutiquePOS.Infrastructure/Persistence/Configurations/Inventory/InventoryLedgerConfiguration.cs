using BoutiquePOS.Domain.Entities.Inventory;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BoutiquePOS.Infrastructure.Persistence.Configurations.Inventory;

public class InventoryLedgerConfiguration : IEntityTypeConfiguration<InventoryLedger>
{
    public void Configure(EntityTypeBuilder<InventoryLedger> builder)
    {
        builder.HasKey(e => e.Id);

        builder.Property(e => e.TenantId).IsRequired();

        // Day 1 — ProductVariantId is now OPTIONAL: boutique variant movements set it,
        // NoshDesk finished-Product / RawMaterial movements set ProductId / RawMaterialId
        // instead. See InventoryLedger.cs doc comments.
        builder.Property(e => e.ProductVariantId).IsRequired(false);
        builder.Property(e => e.ProductId).IsRequired(false);
        builder.Property(e => e.RawMaterialId).IsRequired(false);
        builder.Property(e => e.ReferenceType).HasMaxLength(100);
        builder.Property(e => e.BatchId).IsRequired(false);
        builder.Property(e => e.PurchaseLotId).IsRequired(false);
        builder.Property(e => e.TerminalId).IsRequired(false);

        builder.Property(e => e.MovementType).IsRequired()
               .HasConversion<string>()
               .HasMaxLength(50);
        builder.Property(e => e.ReferenceId).IsRequired();
        builder.Property(e => e.QuantityBefore).IsRequired();
        builder.Property(e => e.QuantityChange).IsRequired();
        builder.Property(e => e.QuantityAfter).IsRequired();
        builder.Property(e => e.Reason).IsRequired().HasMaxLength(500);
        builder.Property(e => e.CreatedByUserId).IsRequired();
        builder.Property(e => e.OccurredAt).IsRequired();

        // Audit queries: filter by tenant + variant/product/material, or tenant + date range
        builder.HasIndex(e => new { e.TenantId, e.ProductVariantId });
        builder.HasIndex(e => new { e.TenantId, e.ProductId });
        builder.HasIndex(e => new { e.TenantId, e.RawMaterialId });
        builder.HasIndex(e => new { e.TenantId, e.OccurredAt });
        builder.HasIndex(e => new { e.TenantId, e.TerminalId });

        builder.HasOne(e => e.ProductVariant)
               .WithMany(v => v.InventoryLedger)
               .HasForeignKey(e => e.ProductVariantId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Product)
               .WithMany()
               .HasForeignKey(e => e.ProductId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.RawMaterial)
               .WithMany()
               .HasForeignKey(e => e.RawMaterialId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Terminal)
               .WithMany()
               .HasForeignKey(e => e.TerminalId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.ToTable("inventory_ledger");
    }
}
