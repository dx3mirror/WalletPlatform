using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WalletPlatform.Shared.Infrastructures.Postgres.Configurators;

namespace WalletPlatform.Shared.Infrastructures.Outbox;

/// <summary>
/// Конфигурация EF Core для InboxMessage.
/// </summary>
public class InboxMessageConfiguration : IEntityTypeConfiguration<InboxMessage>
{
    public void Configure(EntityTypeBuilder<InboxMessage> builder)
    {
        builder.ToTable("inbox_messages");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.Type)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(x => x.Payload)
            .IsRequired()
            .HasColumnType("jsonb");

        builder.Property(x => x.ReceivedAtUtc)
            .IsRequired()
            .IsTimestampTz()
            .HasDefaultValueSql("now()");

        builder.Property(x => x.ProcessedAtUtc)
            .HasColumnType("timestamptz");

        builder.Property(x => x.Error)
            .HasMaxLength(2000);

        builder.Property(x => x.ConsumerName)
            .HasMaxLength(128);

        // Index для проверки идемпотентности
        builder.HasIndex(x => x.Id)
            .IsUnique();

        // Index для мониторинга необработанных
        builder.HasIndex(x => x.ProcessedAtUtc)
            .HasFilter("\"ProcessedAtUtc\" IS NULL")
            .HasDatabaseName("IX_inbox_messages_unprocessed");
    }
}
