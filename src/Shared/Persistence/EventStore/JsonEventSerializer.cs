using System.Collections.Frozen;
using System.Runtime.CompilerServices;
using System.Text.Json;
using WalletPlatform.Shared.Infrastructures.EventStore;

namespace WalletPlatform.Shared.Persistence.EventStore;

/// <summary>
/// Базовый JSON сериализатор событий.
/// </summary>
/// <typeparam name="TEvent">Базовый тип события.</typeparam>
public abstract class JsonEventSerializer<TEvent> : IEventSerializer<TEvent>
    where TEvent : class
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };

    private readonly FrozenDictionary<string, Type> _typeMap;
    private readonly FrozenDictionary<Type, string> _nameMap;

    protected JsonEventSerializer()
    {
        var mappings = RegisterEventTypes().ToList();
        _typeMap = mappings.ToFrozenDictionary(x => x.TypeName, x => x.EventType);
        _nameMap = mappings.ToFrozenDictionary(x => x.EventType, x => x.TypeName);
    }

    /// <summary>
    /// Регистрирует маппинг типов событий.
    /// </summary>
    /// <example>
    /// yield return ("AccountOpened", typeof(AccountOpenedEvent));
    /// yield return ("BalanceChanged", typeof(BalanceChangedEvent));
    /// </example>
    protected abstract IEnumerable<(string TypeName, Type EventType)> RegisterEventTypes();

    /// <inheritdoc/>
    public TEvent Deserialize(EventStoreRow row)
    {
        if (!_typeMap.TryGetValue(row.Type, out var eventType))
        {
            throw new InvalidOperationException($"Unknown event type: '{row.Type}'");
        }

        var @event = JsonSerializer.Deserialize(row.Payload, eventType, JsonOptions)
            ?? throw new InvalidOperationException($"Failed to deserialize event: '{row.Type}'");

        return (TEvent)@event;
    }

    /// <inheritdoc/>
    public EventData Serialize(TEvent @event)
    {
        var eventType = @event.GetType();

        if (!_nameMap.TryGetValue(eventType, out var typeName))
        {
            throw new InvalidOperationException($"Unregistered event type: '{eventType.Name}'");
        }

        var eventId = GetEventId(@event);
        var payload = JsonSerializer.Serialize(@event, eventType, JsonOptions);
        var metadata = GetMetadata(@event);

        return new EventData(eventId, typeName, payload, metadata);
    }

    /// <summary>
    /// Получает EventId из события. По умолчанию — новый Guid.
    /// Переопредели если у события есть свой MessageId.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected virtual Guid GetEventId(TEvent @event) => Guid.NewGuid();

    /// <summary>
    /// Получает метаданные из события. По умолчанию — null.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected virtual string? GetMetadata(TEvent @event) => null;
}

