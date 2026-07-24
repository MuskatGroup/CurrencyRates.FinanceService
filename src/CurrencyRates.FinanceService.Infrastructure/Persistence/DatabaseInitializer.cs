using CurrencyRates.FinanceService.Domain.Entities;
using CurrencyRates.FinanceService.Infrastructure.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CurrencyRates.FinanceService.Infrastructure.Persistence;

/// <summary>
/// Инициализация runtime-данных FinanceService (seed). Схема БД — зона MigrationService.
/// </summary>
public static class DatabaseInitializer
{
    // BCrypt hash for password "Demo123!" (cost 11).
    private const string SeedPasswordHash = "$2a$11$oOOWM3qRbpSQBlxZ3f08ped73S6wMe.BE3kZMX84PCcq5/NEle9E6";

    /// <summary>
    /// Выполняет опциональный seed демо-данных при старте приложения.
    /// </summary>
    /// <param name="serviceProvider">Корневой DI-контейнер приложения.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    public static async Task InitializeAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken = default)
    {
        await using var scope = serviceProvider.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<FinanceDbContext>();
        var seedOptions = scope.ServiceProvider.GetRequiredService<IOptions<SeedOptions>>().Value;
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(DatabaseInitializer));

        // Schema is owned by CurrencyRates.MigrationService — do not call MigrateAsync here.
        if (!seedOptions.Enabled)
        {
            logger.LogInformation("Seed skipped: Seed:Enabled=false");
            return;
        }

        logger.LogInformation(
            "Seed started. TestUserId={TestUserId} TestUserName={TestUserName}",
            seedOptions.TestUserId,
            seedOptions.TestUserName);

        await SeedAsync(dbContext, seedOptions, cancellationToken);
        logger.LogInformation("Seed completed");
    }

    private static async Task SeedAsync(
        FinanceDbContext dbContext,
        SeedOptions seedOptions,
        CancellationToken cancellationToken)
    {
        await SeedCurrenciesAsync(dbContext, cancellationToken);
        await SeedUserAsync(dbContext, seedOptions, cancellationToken);
        await SeedFavoritesAsync(dbContext, seedOptions, cancellationToken);
    }

    private static async Task SeedCurrenciesAsync(FinanceDbContext dbContext, CancellationToken cancellationToken)
    {
        var currencies = new[]
        {
            new Currency { Id = "USD", Name = "US Dollar", Rate = 90.50m },
            new Currency { Id = "EUR", Name = "Euro", Rate = 98.20m },
            new Currency { Id = "CNY", Name = "Chinese Yuan", Rate = 12.40m }
        };

        foreach (var currency in currencies)
        {
            var exists = await dbContext.Currencies
                .AnyAsync(item => item.Id == currency.Id, cancellationToken);

            if (!exists)
            {
                dbContext.Currencies.Add(currency);
            }
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static async Task SeedUserAsync(
        FinanceDbContext dbContext,
        SeedOptions seedOptions,
        CancellationToken cancellationToken)
    {
        var exists = await dbContext.Users
            .AnyAsync(user => user.Id == seedOptions.TestUserId, cancellationToken);

        if (exists)
        {
            return;
        }

        dbContext.Users.Add(new User
        {
            Id = seedOptions.TestUserId,
            Name = seedOptions.TestUserName,
            Password = SeedPasswordHash
        });

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static async Task SeedFavoritesAsync(
        FinanceDbContext dbContext,
        SeedOptions seedOptions,
        CancellationToken cancellationToken)
    {
        var favoriteCurrencyIds = new[] { "USD", "EUR" };

        foreach (var currencyId in favoriteCurrencyIds)
        {
            var exists = await dbContext.Favorites.AnyAsync(
                favorite => favorite.UserId == seedOptions.TestUserId && favorite.CurrencyId == currencyId,
                cancellationToken);

            if (!exists)
            {
                dbContext.Favorites.Add(new Favorite
                {
                    UserId = seedOptions.TestUserId,
                    CurrencyId = currencyId
                });
            }
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
