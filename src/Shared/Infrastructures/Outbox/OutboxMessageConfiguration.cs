using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WalletPlatform.Shared.Infrastructures.Postgres.Configurators;

namespace WalletPlatform.Shared.Infrastructures.Outbox;

/// <summary>
/// Конфигурация EF Core для OutboxMessage.
/// </summary>
public class OutboxMessageConfiguration : IEntityTypeConfiguration<OutboxMessage>
{
    public void Configure(EntityTypeBuilder<OutboxMessage> builder)
    {
        builder.ToTable("outbox_messages");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.Type)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(x => x.AggregateId)
            .IsRequired();

        builder.Property(x => x.AggregateType)
            .IsRequired()
            .HasMaxLength(128);

        builder.Property(x => x.Payload)
            .IsRequired()
            .HasColumnType("jsonb");

        builder.Property(x => x.CorrelationId)
            .HasMaxLength(128);

        builder.Property(x => x.CausationId)
            .HasMaxLength(128);

        builder.Property(x => x.OccurredAtUtc)
            .IsRequired()
            .IsTimestampTz();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired()
            .IsTimestampTz()
            .HasDefaultValueSql("now()");

        builder.Property(x => x.ProcessedAtUtc)
            .HasColumnType("timestamptz");

        builder.Property(x => x.Error)
            .HasMaxLength(2000);

        builder.Property(x => x.RetryCount)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(x => x.NextRetryAtUtc)
            .HasColumnType("timestamptz");

        // Index для выборки необработанных
        builder.HasIndex(x => new { x.ProcessedAtUtc, x.NextRetryAtUtc })
            .HasFilter("\"ProcessedAtUtc\" IS NULL")
            .HasDatabaseName("IX_outbox_messages_unprocessed");

        // Index для ordering
        builder.HasIndex(x => x.CreatedAtUtc);

        // Index по агрегату
        builder.HasIndex(x => x.AggregateId);
    }
}
