using Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Database.Seed;

public sealed class IdentitySeeder(ApplicationDbContext db, IConfiguration configuration)
{
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        string? phoneNumber = configuration["Seed:AdminPhoneNumber"];
        if (string.IsNullOrWhiteSpace(phoneNumber)
            || await db.Users.AnyAsync(u => u.PhoneNumber == phoneNumber, cancellationToken))
        {
            return;
        }

        Guid adminRoleId = await db.Roles.Where(r => r.Name == "Admin").Select(r => r.Id).SingleAsync(cancellationToken);
        var admin = new User { Id = Guid.CreateVersion7(), PhoneNumber = phoneNumber };

        db.Users.Add(admin);
        db.UserRoles.Add(new UserRole { Id = Guid.CreateVersion7(), UserId = admin.Id, RoleId = adminRoleId });
        await db.SaveChangesAsync(cancellationToken);
    }
}
