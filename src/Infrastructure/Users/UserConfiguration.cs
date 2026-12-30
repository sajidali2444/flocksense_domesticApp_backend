using Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Users;

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(u => u.Id);
        builder.Property(u => u.PhoneNumber).HasMaxLength(20);
        builder.Property(u => u.Email).HasMaxLength(256);
        builder.HasIndex(u => u.PhoneNumber).IsUnique().HasFilter("is_deleted = false");
        builder.HasQueryFilter(u => !u.IsDeleted);
    }
}
