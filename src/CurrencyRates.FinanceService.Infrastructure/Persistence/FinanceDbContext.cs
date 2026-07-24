using CurrencyRates.FinanceService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CurrencyRates.FinanceService.Infrastructure.Persistence;

/// <summary>
/// Контекст EF Core для таблиц валют, пользователей и избранного.
/// </summary>
public sealed class FinanceDbContext(DbContextOptions<FinanceDbContext> options) : DbContext(options)
{
    /// <summary>
    /// Справочник валют с актуальными курсами.
    /// </summary>
    public DbSet<Currency> Currencies => Set<Currency>();

    /// <summary>
    /// Пользователи системы.
    /// </summary>
    public DbSet<User> Users => Set<User>();

    /// <summary>
    /// Связи пользователей с избранными валютами.
    /// </summary>
    public DbSet<Favorite> Favorites => Set<Favorite>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FinanceDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
