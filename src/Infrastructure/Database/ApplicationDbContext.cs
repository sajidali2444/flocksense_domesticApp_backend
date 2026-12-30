using Application.Abstractions.Data;
using Domain.Products;
using Domain.Users;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Infrastructure.Database;

public sealed class ApplicationDbContext(
    DbContextOptions<ApplicationDbContext> options,
    DomainEventDispatcher dispatcher)
    : DbContext(options), IApplicationDbContext
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<OtpCode> OtpCodes => Set<OtpCode>();

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        List<Entity> entities = ChangeTracker.Entries<Entity>().Select(e => e.Entity).ToList();
        List<IDomainEvent> domainEvents = entities.SelectMany(e => e.DomainEvents).ToList();

        int written = await base.SaveChangesAsync(cancellationToken);

        entities.ForEach(e => e.ClearDomainEvents());
        await dispatcher.DispatchAsync(domainEvents, cancellationToken);

        return written;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        // Ids are assigned in code, so EF must not treat a set Id as an existing row.
        foreach (var entityType in modelBuilder.Model.GetEntityTypes()
            .Where(t => typeof(Entity).IsAssignableFrom(t.ClrType)))
        {
            modelBuilder.Entity(entityType.ClrType).Property(nameof(Entity.Id)).ValueGeneratedNever();
            modelBuilder.Entity(entityType.ClrType).Ignore(nameof(Entity.DomainEvents));
        }
    }
}
