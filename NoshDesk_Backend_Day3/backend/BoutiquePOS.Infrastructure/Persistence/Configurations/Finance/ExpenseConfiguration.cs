using BoutiquePOS.Domain.Entities.Finance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BoutiquePOS.Infrastructure.Persistence.Configurations.Finance;

public class ExpenseConfiguration : IEntityTypeConfiguration<Expense>
{
    public void Configure(EntityTypeBuilder<Expense> builder)
    {
        builder.ToTable("expenses");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Scope).HasConversion<string>().HasMaxLength(20);
        builder.Property(e => e.Classification).HasConversion<string>().HasMaxLength(20);
        builder.Property(e => e.Category).IsRequired().HasMaxLength(100);
        builder.Property(e => e.PaidBy).HasMaxLength(200);
        builder.Property(e => e.Notes).HasMaxLength(1000);
        builder.Property(e => e.Amount).HasColumnType("numeric(18,2)");

        builder.HasOne(e => e.Terminal)
               .WithMany()
               .HasForeignKey(e => e.TerminalId)
               .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(e => new { e.TenantId, e.ExpenseDate });
    }
}
