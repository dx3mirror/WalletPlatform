using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace WalletPlatform.Shared.Infrastructures.Postgres.Configurators;

/// <summary>
/// Helper для работы с builder'ом свойств.
/// Все методы инлайнятся для минимальных накладных расходов.
/// </summary>
public static class PropertyBuilderHelper
{
    #region DateTimeOffset (preferred)

    /// <summary>
    /// Помечает DateTimeOffset поле как timestamptz с default now().
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PropertyBuilder<DateTimeOffset> IsTimestampTz(this PropertyBuilder<DateTimeOffset> builder)
        => builder.HasColumnType("timestamptz").HasDefaultValueSql("now()");

    /// <summary>
    /// Помечает DateTimeOffset поле как timestamptz без default.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PropertyBuilder<DateTimeOffset> IsTimestampTzWithoutDefault(this PropertyBuilder<DateTimeOffset> builder)
        => builder.HasColumnType("timestamptz");

    /// <summary>
    /// Помечает nullable DateTimeOffset поле как timestamptz.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PropertyBuilder<DateTimeOffset?> IsTimestampTz(this PropertyBuilder<DateTimeOffset?> builder)
        => builder.HasColumnType("timestamptz");

    #endregion

    #region DateTime (legacy)

    /// <summary>
    /// [Legacy] Помечает DateTime поле как timestamp с default now().
    /// Prefer DateTimeOffset + IsTimestampTz().
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PropertyBuilder<DateTime> IsTimestamp(this PropertyBuilder<DateTime> builder)
        => builder.HasColumnType("timestamp").HasDefaultValueSql("now()");

    /// <summary>
    /// [Legacy] Помечает DateTime поле как timestamp без default.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PropertyBuilder<DateTime> IsTimestampWithoutDefault(this PropertyBuilder<DateTime> builder)
        => builder.HasColumnType("timestamp");

    /// <summary>
    /// [Legacy] Помечает nullable DateTime поле как timestamp.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PropertyBuilder<DateTime?> IsTimestampWithoutDefault(this PropertyBuilder<DateTime?> builder)
        => builder.HasColumnType("timestamp");

    #endregion

    #region String types

    /// <summary>
    /// Помечает поле как JSON (jsonb для лучшей производительности).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PropertyBuilder<string?> IsJsonB(this PropertyBuilder<string?> builder)
        => builder.HasColumnType("jsonb");

    /// <summary>
    /// Помечает поле как JSON (jsonb).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PropertyBuilder<string> IsJsonBNonNullable(this PropertyBuilder<string> builder)
        => builder.HasColumnType("jsonb");

    /// <summary>
    /// [Legacy] Помечает поле как json (без индексации).
    /// Prefer IsJsonB() для лучшей производительности.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PropertyBuilder<string?> IsJson(this PropertyBuilder<string?> builder)
        => builder.HasColumnType("json");

    /// <summary>
    /// [Legacy] Помечает поле как json.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PropertyBuilder<string> IsJsonNonNullable(this PropertyBuilder<string> builder)
        => builder.HasColumnType("json");

    /// <summary>
    /// Помечает поле как Text (unlimited length).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PropertyBuilder<string?> IsText(this PropertyBuilder<string?> builder)
        => builder.HasColumnType("text");

    /// <summary>
    /// Помечает поле как Text.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PropertyBuilder<string> IsTextNonNullable(this PropertyBuilder<string> builder)
        => builder.HasColumnType("text");

    #endregion

    #region Numeric types

    /// <summary>
    /// Помечает поле как decimal (18,2) — стандарт для денег.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PropertyBuilder<decimal?> IsDecimal(this PropertyBuilder<decimal?> builder)
        => builder.HasColumnType("decimal(18,2)");

    /// <summary>
    /// Помечает поле как decimal (18,2).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PropertyBuilder<decimal> IsDecimal(this PropertyBuilder<decimal> builder)
        => builder.HasColumnType("decimal(18,2)");

    /// <summary>
    /// Помечает поле как decimal с кастомной точностью.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PropertyBuilder<decimal> IsDecimal(this PropertyBuilder<decimal> builder, int precision, int scale)
        => builder.HasPrecision(precision, scale);

    /// <summary>
    /// Помечает поле как numeric (28,18) — для крипто с высокой точностью.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PropertyBuilder<decimal> IsCryptoAmount(this PropertyBuilder<decimal> builder)
        => builder.HasPrecision(28, 18);

    /// <summary>
    /// Помечает поле как bigint.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PropertyBuilder<long> IsBigInt(this PropertyBuilder<long> builder)
        => builder.HasColumnType("bigint").IsRequired();

    /// <summary>
    /// Помечает поле как bigint nullable.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PropertyBuilder<long?> IsBigInt(this PropertyBuilder<long?> builder)
        => builder.HasColumnType("bigint");

    /// <summary>
    /// Помечает поле как integer.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PropertyBuilder<int?> IsInteger(this PropertyBuilder<int?> builder)
        => builder.HasColumnType("integer");

    /// <summary>
    /// Помечает поле как integer.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PropertyBuilder<int> IsInteger(this PropertyBuilder<int> builder)
        => builder.HasColumnType("integer").IsRequired();

    /// <summary>
    /// Помечает поле как smallint.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PropertyBuilder<short> IsSmallInt(this PropertyBuilder<short> builder)
        => builder.HasColumnType("smallint").IsRequired();

    /// <summary>
    /// Помечает поле как smallint nullable.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PropertyBuilder<short?> IsSmallInt(this PropertyBuilder<short?> builder)
        => builder.HasColumnType("smallint");

    /// <summary>
    /// Помечает byte поле как smallint.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PropertyBuilder<byte?> IsSmallInt(this PropertyBuilder<byte?> builder)
        => builder.HasColumnType("smallint");

    /// <summary>
    /// Помечает byte поле как smallint.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PropertyBuilder<byte> IsSmallInt(this PropertyBuilder<byte> builder)
        => builder.HasColumnType("smallint");

    #endregion

    #region UUID / Boolean

    /// <summary>
    /// Помечает поле как uuid.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PropertyBuilder<Guid?> IsUuid(this PropertyBuilder<Guid?> builder)
        => builder.HasColumnType("uuid");

    /// <summary>
    /// Помечает поле как uuid required.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PropertyBuilder<Guid> IsUuid(this PropertyBuilder<Guid> builder)
        => builder.HasColumnType("uuid").IsRequired();

    /// <summary>
    /// [Alias] Помечает поле как uuid.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PropertyBuilder<Guid?> IsGuid(this PropertyBuilder<Guid?> builder)
        => builder.IsUuid();

    /// <summary>
    /// [Alias] Помечает поле как uuid required.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PropertyBuilder<Guid> IsGuid(this PropertyBuilder<Guid> builder)
        => builder.IsUuid();

    /// <summary>
    /// Помечает поле как boolean required.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PropertyBuilder<bool> IsBoolean(this PropertyBuilder<bool> builder)
        => builder.HasColumnType("boolean").IsRequired();

    /// <summary>
    /// Помечает поле как boolean nullable.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PropertyBuilder<bool?> IsBoolean(this PropertyBuilder<bool?> builder)
        => builder.HasColumnType("boolean");

    #endregion

    #region Enums

    /// <summary>
    /// Помечает Enum поле для хранения как PostgreSQL enum.
    /// Требует HasEnumType() в ModelBuilder.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PropertyBuilder<TEnum> IsEnum<TEnum>(this PropertyBuilder<TEnum> builder) where TEnum : struct, Enum
        => builder.HasColumnType(GetEnumTypeName<TEnum>());

    /// <summary>
    /// Помечает nullable Enum поле для хранения как PostgreSQL enum.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PropertyBuilder<TEnum?> IsEnum<TEnum>(this PropertyBuilder<TEnum?> builder) where TEnum : struct, Enum
        => builder.HasColumnType(GetEnumTypeName<TEnum>());

    /// <summary>
    /// Помечает Enum поле для хранения как text (string conversion).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PropertyBuilder<TEnum> IsTextEnum<TEnum>(this PropertyBuilder<TEnum> builder) where TEnum : struct, Enum
        => builder.HasColumnType("text").HasConversion<string>();

    /// <summary>
    /// Помечает nullable Enum поле для хранения как text.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PropertyBuilder<TEnum?> IsTextEnum<TEnum>(this PropertyBuilder<TEnum?> builder) where TEnum : struct, Enum
        => builder.HasColumnType("text").HasConversion<string>();

    // Кэш имён enum типов (ToLowerInvariant выполняется один раз)
    private static class EnumTypeNameCache<TEnum> where TEnum : struct, Enum
    {
        public static readonly string Name = typeof(TEnum).Name.ToLowerInvariant();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string GetEnumTypeName<TEnum>() where TEnum : struct, Enum
        => EnumTypeNameCache<TEnum>.Name;

    #endregion

    #region Indexes

    /// <summary>
    /// Создает индекс для поля.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static EntityTypeBuilder<T> CreateIndex<T>(
        this EntityTypeBuilder<T> builder, 
        string propertyName, 
        string indexName) where T : class
    {
        builder.HasIndex(propertyName).HasDatabaseName(indexName);
        return builder;
    }

    /// <summary>
    /// Создает уникальный индекс для поля.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static EntityTypeBuilder<T> CreateUniqueIndex<T>(
        this EntityTypeBuilder<T> builder, 
        string propertyName, 
        string indexName) where T : class
    {
        builder.HasIndex(propertyName).IsUnique().HasDatabaseName(indexName);
        return builder;
    }

    /// <summary>
    /// Создает составной индекс.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static EntityTypeBuilder<T> CreateCompositeIndex<T>(
        this EntityTypeBuilder<T> builder,
        string indexName,
        params string[] propertyNames) where T : class
    {
        builder.HasIndex(propertyNames).HasDatabaseName(indexName);
        return builder;
    }

    /// <summary>
    /// Создает уникальный составной индекс.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static EntityTypeBuilder<T> CreateUniqueCompositeIndex<T>(
        this EntityTypeBuilder<T> builder,
        string indexName,
        params string[] propertyNames) where T : class
    {
        builder.HasIndex(propertyNames).IsUnique().HasDatabaseName(indexName);
        return builder;
    }

    #endregion
}

/// <summary>
/// Константы длины свойств (const для compile-time inlining).
/// </summary>
public static class PropertyLength
{
    public const int Tiny = 2;
    public const int Code = 3;
    public const int Short = 20;
    public const int Name = 40;
    public const int Title = 60;
    public const int Address = 100;     // Blockchain address
    public const int Hash = 66;         // Tx hash (0x + 64 hex)
    public const int Description = 200;
    public const int LongText = 400;
    public const int Content = 2000;
    public const int Max = 8000;
}
