using BoutiquePOS.Domain.Entities.Production;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BoutiquePOS.Infrastructure.Persistence.Configurations.Production;

public class RecipeItemConfiguration : IEntityTypeConfiguration<RecipeItem>
{
    public void Configure(EntityTypeBuilder<RecipeItem> builder)
    {
        builder.ToTable("recipe_items");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.QuantityRequired).HasColumnType("numeric(18,4)").IsRequired();
        builder.Property(e => e.Unit).IsRequired().HasMaxLength(20);

        builder.HasOne(e => e.RawMaterial)
               .WithMany(r => r.RecipeItems)
               .HasForeignKey(e => e.RawMaterialId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => new { e.TenantId, e.RecipeId });
    }
}
