using Domain.Products;
using Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Products;

internal sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.PricePerDozen).HasPrecision(18, 2);
        builder.Property(p => p.Currency).HasMaxLength(3);
        builder.HasOne<User>().WithMany().HasForeignKey(p => p.SellerId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(p => new { p.SellerId, p.EggType, p.Currency }).IsUnique().HasFilter("is_deleted = false");
        builder.HasQueryFilter(p => !p.IsDeleted);
    }
}
