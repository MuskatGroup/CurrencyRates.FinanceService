using CurrencyRates.FinanceService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurrencyRates.FinanceService.Infrastructure.Persistence.Configurations;

/// <summary>
/// Конфигурация EF Core для сущности <see cref="Currency"/> и таблицы <c>currency</c>.
/// </summary>
public sealed class CurrencyConfiguration : IEntityTypeConfiguration<Currency>
{
    /// <summary>
    /// Задаёт схему таблицы, ключи и ограничения столбцов.
    /// </summary>
    /// <param name="builder">Построитель конфигурации сущности.</param>
    public void Configure(EntityTypeBuilder<Currency> builder)
    {
        builder.ToTable("currency");

        builder.HasKey(currency => currency.Id);

        builder.Property(currency => currency.Id)
            .HasColumnName("id")
            .HasMaxLength(16);

        builder.Property(currency => currency.Name)
            .HasColumnName("name")
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(currency => currency.Rate)
            .HasColumnName("rate")
            .HasPrecision(18, 6)
            .IsRequired();
    }
}
