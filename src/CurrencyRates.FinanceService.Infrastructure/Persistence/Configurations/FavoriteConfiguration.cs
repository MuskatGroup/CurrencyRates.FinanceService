using CurrencyRates.FinanceService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurrencyRates.FinanceService.Infrastructure.Persistence.Configurations;

/// <summary>
/// Конфигурация EF Core для сущности <see cref="Favorite"/> и таблицы <c>favorites</c>.
/// </summary>
public sealed class FavoriteConfiguration : IEntityTypeConfiguration<Favorite>
{
    /// <summary>
    /// Задаёт составной ключ, внешние ключи и связи с пользователем и валютой.
    /// </summary>
    /// <param name="builder">Построитель конфигурации сущности.</param>
    public void Configure(EntityTypeBuilder<Favorite> builder)
    {
        builder.ToTable("favorites");

        builder.HasKey(favorite => new { favorite.UserId, favorite.CurrencyId });

        builder.Property(favorite => favorite.UserId)
            .HasColumnName("user_id");

        builder.Property(favorite => favorite.CurrencyId)
            .HasColumnName("currency_id")
            .HasMaxLength(16);

        builder.HasOne(favorite => favorite.User)
            .WithMany(user => user.Favorites)
            .HasForeignKey(favorite => favorite.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(favorite => favorite.Currency)
            .WithMany(currency => currency.Favorites)
            .HasForeignKey(favorite => favorite.CurrencyId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
