using BoutiquePOS.Domain.Entities.Production;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BoutiquePOS.Infrastructure.Persistence.Configurations.Production;

public class StockAllocationLineConfiguration : IEntityTypeConfiguration<StockAllocationLine>
{
    public void Configure(EntityTypeBuilder<StockAllocationLine> builder)
    {
        builder.ToTable("stock_allocation_lines");
        builder.HasKey(e => e.Id);

        foreach (var money in new[]
        {
            nameof(StockAllocationLine.QuantityAllocated), nameof(StockAllocationLine.QuantitySold),
            nameof(StockAllocationLine.QuantityReturned), nameof(StockAllocationLine.QuantityWasted),
            nameof(StockAllocationLine.QuantityAtTerminal)
        })
        {
            builder.Property(money).HasColumnType("numeric(18,4)");
        }

        // Unidirectional: ProductionBatch does not expose a StockAllocationLine collection
        // (its Allocations navigation is the StockAllocation header, not these lines).
        builder.HasOne(e => e.ProductionBatch)
               .WithMany()
               .HasForeignKey(e => e.ProductionBatchId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => new { e.TenantId, e.ProductionBatchId });
    }
}
