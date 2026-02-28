using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace WalletPlatform.Shared.Infrastructures.Postgres.Configurations.Converters;

/// <summary>
/// Конвертер DateTimeOffset для PostgreSQL (timestamptz).
/// Гарантирует сохранение и чтение в UTC.
/// </summary>
public sealed class DateTimeOffsetUtcConverter : ValueConverter<DateTimeOffset, DateTimeOffset>
{
    public static readonly DateTimeOffsetUtcConverter Instance = new();

    private DateTimeOffsetUtcConverter() 
        : base(
            v => v.ToUniversalTime(),
            v => v.ToUniversalTime())
    {
    }
}

/// <summary>
/// Конвертер nullable DateTimeOffset для PostgreSQL (timestamptz).
/// </summary>
public sealed class NullableDateTimeOffsetUtcConverter : ValueConverter<DateTimeOffset?, DateTimeOffset?>
{
    public static readonly NullableDateTimeOffsetUtcConverter Instance = new();

    private NullableDateTimeOffsetUtcConverter()
        : base(
            v => v.HasValue ? v.Value.ToUniversalTime() : null,
            v => v.HasValue ? v.Value.ToUniversalTime() : null)
    {
    }
}

