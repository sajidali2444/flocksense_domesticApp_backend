using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Database.Seed;

public static class DatabaseSeeder
{
    public static async Task InitializeDatabaseAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var provider = scope.ServiceProvider;

        await provider.GetRequiredService<ApplicationDbContext>().Database.MigrateAsync(cancellationToken);
        await provider.GetRequiredService<ReferenceDataSeeder>().SeedAsync(cancellationToken);
        await provider.GetRequiredService<IdentitySeeder>().SeedAsync(cancellationToken);

        if (provider.GetRequiredService<IConfiguration>().GetValue<bool>("Seed:DemoData"))
        {
            await provider.GetRequiredService<DemoDataSeeder>().SeedAsync(cancellationToken);
        }
    }
}
