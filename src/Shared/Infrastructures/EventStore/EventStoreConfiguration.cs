using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace WalletPlatform.Shared.Infrastructures.EventStore;

/// <summary>
/// Базовая конфигурация таблицы EventStore для EF Core.
/// </summary>
/// <typeparam name="TRow">Тип строки события.</typeparam>
public abstract class EventStoreConfiguration<TRow> : IEntityTypeConfiguration<TRow>
    where TRow : EventStoreRow
{
    /// <summary>
    /// Имя таблицы.
    /// </summary>
    protected abstract string TableName { get; }

    /// <summary>
    /// Схема (по умолчанию — null = public).
    /// </summary>
    protected virtual string? Schema => null;

    public void Configure(EntityTypeBuilder<TRow> builder)
    {
        // Таблица с check constraint
        builder.ToTable(TableName, Schema, t =>
        {
            t.HasCheckConstraint($"CK_{TableName}_Version_NonNegative", "\"Version\" >= 0");
        });

        // Композитный ключ: (AggregateId, Version)
        builder.HasKey(x => new { x.AggregateId, x.Version });

        // Уникальность EventId
        builder.HasIndex(x => x.EventId).IsUnique();

        // Индекс для чтения стрима
        builder.HasIndex(x => new { x.AggregateId, x.Version });

        // Колонки
        builder.Property(x => x.AggregateId)
            .IsRequired();

        builder.Property(x => x.Version)
            .IsRequired();

        builder.Property(x => x.EventId)
            .IsRequired();

        builder.Property(x => x.Type)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(x => x.Payload)
            .IsRequired()
            .HasColumnType("jsonb");

        builder.Property(x => x.Metadata)
            .IsRequired()
            .HasDefaultValue("{}")
            .HasColumnType("jsonb");

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired()
            .HasColumnType("timestamptz")
            .HasDefaultValueSql("now()");

        // Дополнительная настройка
        ConfigureAdditional(builder);
    }

    /// <summary>
    /// Дополнительная настройка (для наследников).
    /// </summary>
    protected virtual void ConfigureAdditional(EntityTypeBuilder<TRow> builder) { }
}

