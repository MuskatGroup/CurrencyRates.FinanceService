using CurrencyRates.FinanceService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurrencyRates.FinanceService.Infrastructure.Persistence.Configurations;

/// <summary>
/// Конфигурация EF Core для сущности <see cref="User"/> и таблицы <c>user</c>.
/// </summary>
public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    /// <summary>
    /// Задаёт схему таблицы, ключи, индексы и ограничения столбцов.
    /// </summary>
    /// <param name="builder">Построитель конфигурации сущности.</param>
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("user");

        builder.HasKey(user => user.Id);

        builder.Property(user => user.Id)
            .HasColumnName("id");

        builder.Property(user => user.Name)
            .HasColumnName("name")
            .HasMaxLength(128)
            .IsRequired();

        builder.HasIndex(user => user.Name)
            .IsUnique();

        builder.Property(user => user.Password)
            .HasColumnName("password")
            .HasMaxLength(256)
            .IsRequired();
    }
}
