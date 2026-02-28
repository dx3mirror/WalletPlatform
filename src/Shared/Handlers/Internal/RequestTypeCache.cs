using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using WalletPlatform.Shared.Handlers.Commands;

namespace WalletPlatform.Shared.Handlers.Internal;

/// <summary>
/// Кэш признака "тип — команда". Убирает повторную рефлексию на hot path.
/// </summary>
internal static class RequestTypeCache
{
    private static readonly ConcurrentDictionary<Type, bool> IsCommandByType = new();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsCommand(Type requestType)
    {
        return IsCommandByType.GetOrAdd(requestType, static t =>
        {
            return typeof(ICommand).IsAssignableFrom(t) ||
                t.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(ICommand<>));
        });
    }
}
