using System.Collections.Concurrent;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using WalletPlatform.Shared.Infrastructures.Postgres.Configurations.Converters;

namespace WalletPlatform.Shared.Infrastructures.Postgres.Configurations;

/// <summary>
/// Расширение для сборщика моделей.
/// Optimized: кэширование рефлексии, singleton конвертеры.
/// </summary>
public static class ModelBuilderExtension
{
    // Кэш свойств по типу для избежания повторной рефлексии
    private static readonly ConcurrentDictionary<Type, PropertyInfo[]> PropertyCache = new();

    /// <summary>
    /// Устанавливает конвертеры DateTimeOffset → UTC для всех свойств модели.
    /// Использует singleton конвертеры для минимизации аллокаций.
    /// </summary>
    public static ModelBuilder SetDateTimeOffsetToUtc(this ModelBuilder modelBuilder)
    {
        ApplyConverterToType(modelBuilder, typeof(DateTimeOffset), DateTimeOffsetUtcConverter.Instance);
        ApplyConverterToType(modelBuilder, typeof(DateTimeOffset?), NullableDateTimeOffsetUtcConverter.Instance);
        return modelBuilder;
    }

    /// <summary>
    /// Применяет конвертер к указанному типу свойств.
    /// Optimized: использует кэш свойств.
    /// </summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static void ApplyConverterToType(ModelBuilder modelBuilder, Type targetType, ValueConverter converter)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            var clrType = entityType.ClrType;
            var properties = GetPropertiesOfType(clrType, targetType);

            for (var i = 0; i < properties.Length; i++)
            {
                modelBuilder.Entity(entityType.Name)
                    .Property(properties[i].Name)
                    .HasConversion(converter);
            }
        }
    }

    /// <summary>
    /// Получает свойства указанного типа с кэшированием.
    /// </summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static PropertyInfo[] GetPropertiesOfType(Type entityType, Type propertyType)
    {
        // Составной ключ: entityType + propertyType
        _ = (entityType, propertyType).GetHashCode();

        // Быстрый путь — ищем в кэше без LINQ
        if (!PropertyCache.TryGetValue(entityType, out var allProperties))
        {
            allProperties = entityType.GetProperties(BindingFlags.Public | BindingFlags.Instance);
            PropertyCache.TryAdd(entityType, allProperties);
        }

        // Фильтрация без LINQ для минимизации аллокаций
        var count = 0;
        for (var i = 0; i < allProperties.Length; i++)
        {
            if (allProperties[i].PropertyType == propertyType)
                count++;
        }

        if (count == 0)
            return [];

        var result = new PropertyInfo[count];
        var index = 0;
        for (var i = 0; i < allProperties.Length; i++)
        {
            if (allProperties[i].PropertyType == propertyType)
                result[index++] = allProperties[i];
        }

        return result;
    }
}
