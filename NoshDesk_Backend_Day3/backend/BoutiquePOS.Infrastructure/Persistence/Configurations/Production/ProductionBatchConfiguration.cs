using BoutiquePOS.Domain.Entities.Production;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BoutiquePOS.Infrastructure.Persistence.Configurations.Production;

public class ProductionBatchConfiguration : IEntityTypeConfiguration<ProductionBatch>
{
    public void Configure(EntityTypeBuilder<ProductionBatch> builder)
    {
        builder.ToTable("production_batches");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.BatchCode).IsRequired().HasMaxLength(50);
        builder.Property(e => e.Notes).HasMaxLength(2000);
        builder.Property(e => e.Status).HasConversion<string>().HasMaxLength(30);

        foreach (var money in new[]
        {
            nameof(ProductionBatch.ActualYield), nameof(ProductionBatch.UnitCostSnapshot),
            nameof(ProductionBatch.TotalBatchCost), nameof(ProductionBatch.QuantityAvailable)
        })
        {
            builder.Property(money).HasColumnType("numeric(18,4)");
        }

        builder.HasOne(e => e.Product)
               .WithMany()
               .HasForeignKey(e => e.ProductId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Recipe)
               .WithMany()
               .HasForeignKey(e => e.RecipeId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => new { e.TenantId, e.BatchCode }).IsUnique();
        builder.HasIndex(e => new { e.TenantId, e.ProductId });
        builder.HasIndex(e => new { e.TenantId, e.ExpiryDate });
    }
}
