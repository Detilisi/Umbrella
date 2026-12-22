using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Umbrella.Application.Abstractions;
using Umbrella.Persistence.Repositories;

namespace Umbrella.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, string databasePath)
    {
        services.AddDbContextFactory<UmbrellaDbContext>(options =>
            options.UseSqlite($"Data Source={databasePath}"));

        services.AddSingleton<IUserRepository, UserRepository>();
        services.AddSingleton<IEmailRepository, EmailRepository>();
        services.AddSingleton<IContactRepository, ContactRepository>();

        return services;
    }

    /// <summary>Applies pending EF Core migrations. Call once at startup, before the UI reads data.</summary>
    public static async Task MigrateDatabaseAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        var factory = services.GetRequiredService<IDbContextFactory<UmbrellaDbContext>>();
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        await db.Database.MigrateAsync(cancellationToken);
    }
}
