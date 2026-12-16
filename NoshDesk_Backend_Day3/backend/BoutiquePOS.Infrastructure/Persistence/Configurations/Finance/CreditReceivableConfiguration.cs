using BoutiquePOS.Domain.Entities.Finance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BoutiquePOS.Infrastructure.Persistence.Configurations.Finance;

public class CreditReceivableConfiguration : IEntityTypeConfiguration<CreditReceivable>
{
    public void Configure(EntityTypeBuilder<CreditReceivable> builder)
    {
        builder.ToTable("credit_receivables");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Status).HasConversion<string>().HasMaxLength(30);
        builder.Property(e => e.WriteOffReason).HasMaxLength(1000);

        foreach (var money in new[]
        {
            nameof(CreditReceivable.OriginalAmount), nameof(CreditReceivable.CollectedAmount),
            nameof(CreditReceivable.Balance), nameof(CreditReceivable.WrittenOffAmount)
        })
        {
            builder.Property(money).HasColumnType("numeric(18,2)");
        }

        builder.HasOne(e => e.Sale)
               .WithMany()
               .HasForeignKey(e => e.SaleId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Customer)
               .WithMany()
               .HasForeignKey(e => e.CustomerId)
               .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(e => new { e.TenantId, e.Status });
        builder.HasIndex(e => e.SaleId).IsUnique();
    }
}
