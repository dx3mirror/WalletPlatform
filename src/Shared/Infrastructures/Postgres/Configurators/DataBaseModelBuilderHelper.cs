using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Npgsql.NameTranslation;

namespace WalletPlatform.Shared.Infrastructures.Postgres.Configurators;

/// <summary>
/// Helper для PostgreSQL enum types.
/// </summary>
/// <remarks>
/// Optimizations:
/// - Кэширование имён типов через generic static cache
/// - AggressiveInlining для hot paths
/// </remarks>
public static class DataBaseModelBuilderHelper
{
    /// <summary>
    /// Регистрирует PostgreSQL enum type в модели.
    /// Вызывать в OnModelCreating.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ModelBuilder HasEnumType<TEnum>(this ModelBuilder modelBuilder) where TEnum : struct, Enum
    {
        return modelBuilder.HasPostgresEnum<TEnum>(
            name: EnumNameCache<TEnum>.LowerName,
            nameTranslator: NpgsqlNullNameTranslator.Instance);
    }

    /// <summary>
    /// Регистрирует PostgreSQL enum type с кастомным именем.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ModelBuilder HasEnumType<TEnum>(this ModelBuilder modelBuilder, string name) where TEnum : struct, Enum
    {
        return modelBuilder.HasPostgresEnum<TEnum>(
            name: name,
            nameTranslator: NpgsqlNullNameTranslator.Instance);
    }

    /// <summary>
    /// Маппинг Enum для NpgsqlDataSource.
    /// Вызывать в ConfigureDataSource конфигуратора.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static NpgsqlDataSourceBuilder MapEnumType<TEnum>(this NpgsqlDataSourceBuilder builder) where TEnum : struct, Enum
    {
        builder.MapEnum<TEnum>(
            EnumNameCache<TEnum>.LowerName,
            nameTranslator: NpgsqlNullNameTranslator.Instance);
        return builder;
    }

    /// <summary>
    /// Маппинг Enum с кастомным именем.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static NpgsqlDataSourceBuilder MapEnumType<TEnum>(this NpgsqlDataSourceBuilder builder, string name) where TEnum : struct, Enum
    {
        builder.MapEnum<TEnum>(name, nameTranslator: NpgsqlNullNameTranslator.Instance);
        return builder;
    }

    // Кэш имён enum (один раз за тип, compile-time inlined)
    private static class EnumNameCache<TEnum> where TEnum : struct, Enum
    {
        public static readonly string LowerName = typeof(TEnum).Name.ToLowerInvariant();
    }
}

/// <summary>
/// Singleton NpgsqlNullNameTranslator для избежания аллокаций.
/// </summary>
file static class NpgsqlNullNameTranslator
{
    public static readonly INpgsqlNameTranslator Instance = new Npgsql.NameTranslation.NpgsqlNullNameTranslator();
}
