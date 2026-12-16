using BoutiquePOS.Domain.Entities.Production;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BoutiquePOS.Infrastructure.Persistence.Configurations.Production;

public class RecipeConfiguration : IEntityTypeConfiguration<Recipe>
{
    public void Configure(EntityTypeBuilder<Recipe> builder)
    {
        builder.ToTable("recipes");
        builder.HasKey(e => e.Id);

        foreach (var money in new[]
        {
            nameof(Recipe.PackagingCost), nameof(Recipe.LabourHours), nameof(Recipe.LabourRate),
            nameof(Recipe.ElectricityHours), nameof(Recipe.ElectricityRate), nameof(Recipe.OverheadPercent),
            nameof(Recipe.SalesExpensePercent), nameof(Recipe.MarketingExpensePercent),
            nameof(Recipe.StandardYield), nameof(Recipe.CalculatedBatchCost),
            nameof(Recipe.CalculatedUnitCost), nameof(Recipe.GrossMarginPercent)
        })
        {
            builder.Property(money).HasColumnType("numeric(18,4)");
        }

        builder.Property(e => e.MakingProcess).HasMaxLength(4000);
        builder.Property(e => e.Notes).HasMaxLength(2000);

        builder.HasOne(e => e.Product)
               .WithMany(p => p.Recipes)
               .HasForeignKey(e => e.ProductId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(e => e.Items)
               .WithOne(i => i.Recipe)
               .HasForeignKey(i => i.RecipeId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(e => new { e.TenantId, e.ProductId, e.IsActiveVersion });
    }
}
