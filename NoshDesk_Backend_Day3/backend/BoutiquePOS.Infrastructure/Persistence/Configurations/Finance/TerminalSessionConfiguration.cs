using BoutiquePOS.Domain.Entities.Finance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BoutiquePOS.Infrastructure.Persistence.Configurations.Finance;

public class TerminalSessionConfiguration : IEntityTypeConfiguration<TerminalSession>
{
    public void Configure(EntityTypeBuilder<TerminalSession> builder)
    {
        builder.ToTable("terminal_sessions");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(e => e.ClosingNote).HasMaxLength(1000);

        foreach (var money in new[]
        {
            nameof(TerminalSession.OpeningFloat), nameof(TerminalSession.CashIn), nameof(TerminalSession.CashOut),
            nameof(TerminalSession.Withdrawals), nameof(TerminalSession.ExpectedCash),
            nameof(TerminalSession.CountedCash), nameof(TerminalSession.Difference)
        })
        {
            builder.Property(money).HasColumnType("numeric(18,2)");
        }

        builder.HasOne(e => e.Terminal)
               .WithMany()
               .HasForeignKey(e => e.TerminalId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => new { e.TenantId, e.TerminalId, e.BusinessDate });
    }
}
