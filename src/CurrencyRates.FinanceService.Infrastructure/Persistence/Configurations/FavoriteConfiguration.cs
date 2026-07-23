using CurrencyRates.FinanceService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurrencyRates.FinanceService.Infrastructure.Persistence.Configurations;

public sealed class FavoriteConfiguration : IEntityTypeConfiguration<Favorite>
{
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
