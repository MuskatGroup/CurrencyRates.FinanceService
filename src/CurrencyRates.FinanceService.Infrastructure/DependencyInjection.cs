using CurrencyRates.FinanceService.Application.Abstractions;
using CurrencyRates.FinanceService.Infrastructure.Options;
using CurrencyRates.FinanceService.Infrastructure.Persistence;
using CurrencyRates.FinanceService.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CurrencyRates.FinanceService.Infrastructure;

/// <summary>
/// Регистрация сервисов слоя Infrastructure в DI-контейнере.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Подключает EF Core, репозитории и опции seed-данных.
    /// </summary>
    /// <param name="services">Коллекция сервисов приложения.</param>
    /// <param name="configuration">Конфигурация приложения (строка подключения, Seed).</param>
    /// <returns>Та же коллекция для цепочки вызовов.</returns>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<SeedOptions>(configuration.GetSection(SeedOptions.SectionName));

        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

        services.AddDbContext<FinanceDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IRatesRepository, RatesRepository>();
        services.AddScoped<IFavoritesRepository, FavoritesRepository>();

        return services;
    }
}
