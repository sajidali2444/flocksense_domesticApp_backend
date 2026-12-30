using System.Text;
using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Abstractions.Notifications;
using Infrastructure.Authentication;
using Infrastructure.Database;
using Infrastructure.Database.Seed;
using Infrastructure.Jobs;
using Infrastructure.Notifications;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using TickerQ.DependencyInjection;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration,
        IHostEnvironment environment)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddHttpContextAccessor();
        services.AddScoped<IUserContext, UserContext>();
        services.AddSingleton<ITokenProvider, TokenProvider>();

        AddDatabase(services, configuration);
        AddAuth(services, configuration);
        AddSms(services, environment);

        services.ConfigureHttpClientDefaults(http => http.AddStandardResilienceHandler());
        services.AddTickerQ(options =>
        {
            options.UseApplicationNamespace("domestic-sales");
            options.SeedCronTickers(crons =>
                crons.Add(RefreshTokenCleanupJob.Name, RefreshTokenCleanupJob.Schedule));
        });

        return services;
    }

    private static void AddSms(IServiceCollection services, IHostEnvironment environment)
    {
        // The log sender prints login codes, so it must never run outside Development.
        if (!environment.IsDevelopment())
        {
            throw new InvalidOperationException("No SMS provider is configured for this environment.");
        }

        services.AddSingleton<ISmsSender, LogSmsSender>();
    }

    private static void AddDatabase(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<DomainEventDispatcher>();
        services.AddScoped<AuditingInterceptor>();

        services.AddDbContext<ApplicationDbContext>((provider, options) => options
            .UseNpgsql(configuration.GetConnectionString("Database"))
            .UseSnakeCaseNamingConvention()
            .AddInterceptors(provider.GetRequiredService<AuditingInterceptor>()));

        services.AddScoped<IApplicationDbContext>(p => p.GetRequiredService<ApplicationDbContext>());

        services.AddScoped<ReferenceDataSeeder>();
        services.AddScoped<IdentitySeeder>();
        services.AddScoped<DemoDataSeeder>();
    }

    private static void AddAuth(IServiceCollection services, IConfiguration configuration)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();

        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure(options =>
            {
                string key = configuration["Jwt:SigningKey"] is { Length: >= 32 } value
                    ? value
                    : throw new InvalidOperationException("Jwt:SigningKey must be at least 32 characters.");

                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = configuration["Jwt:Issuer"],
                    ValidAudience = configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
                };
            });

        services.AddAuthorization();
        services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
        services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();
    }
}
