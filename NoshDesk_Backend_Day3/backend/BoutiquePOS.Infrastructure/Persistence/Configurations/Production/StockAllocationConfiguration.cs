using BoutiquePOS.Domain.Entities.Production;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BoutiquePOS.Infrastructure.Persistence.Configurations.Production;

public class StockAllocationConfiguration : IEntityTypeConfiguration<StockAllocation>
{
    public void Configure(EntityTypeBuilder<StockAllocation> builder)
    {
        builder.ToTable("stock_allocations");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Notes).HasMaxLength(1000);

        builder.HasOne(e => e.Terminal)
               .WithMany()
               .HasForeignKey(e => e.TerminalId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(e => e.Lines)
               .WithOne(l => l.StockAllocation)
               .HasForeignKey(l => l.StockAllocationId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(e => new { e.TenantId, e.TerminalId });
    }
}
