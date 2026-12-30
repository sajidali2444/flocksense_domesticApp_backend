using Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Database.Seed;

public sealed class ReferenceDataSeeder(ApplicationDbContext db)
{
    private static readonly Dictionary<string, string[]> RolePermissionMap = new()
    {
        ["Admin"] = ["products.create", "products.read"],
        ["Seller"] = ["products.create", "products.read"],
        ["Customer"] = ["products.read"],
        ["Rider"] = []
    };

    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        List<Role> roles = await db.Roles.ToListAsync(cancellationToken);
        List<Permission> permissions = await db.Permissions.ToListAsync(cancellationToken);
        List<RolePermission> links = await db.RolePermissions.ToListAsync(cancellationToken);

        foreach (var (roleName, permissionNames) in RolePermissionMap)
        {
            Role? role = roles.Find(r => r.Name == roleName);
            if (role is null)
            {
                role = new Role { Id = Guid.CreateVersion7(), Name = roleName };
                roles.Add(role);
                db.Roles.Add(role);
            }

            foreach (string permissionName in permissionNames)
            {
                Permission? permission = permissions.Find(p => p.Name == permissionName);
                if (permission is null)
                {
                    permission = new Permission { Id = Guid.CreateVersion7(), Name = permissionName };
                    permissions.Add(permission);
                    db.Permissions.Add(permission);
                }

                if (!links.Exists(l => l.RoleId == role.Id && l.PermissionId == permission.Id))
                {
                    db.RolePermissions.Add(new RolePermission
                    {
                        Id = Guid.CreateVersion7(),
                        RoleId = role.Id,
                        PermissionId = permission.Id
                    });
                }
            }
        }

        await db.SaveChangesAsync(cancellationToken);
    }
}
