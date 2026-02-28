using WalletPlatform.Shared.Infrastructures.EventStore;

namespace WalletPlatform.Shared.Persistence.EventStore;

/// <summary>
/// Сериализатор доменных событий.
/// </summary>
/// <typeparam name="TEvent">Базовый тип события.</typeparam>
public interface IEventSerializer<TEvent> where TEvent : class
{
    /// <summary>
    /// Десериализует строку события в доменное событие.
    /// </summary>
    TEvent Deserialize(EventStoreRow row);

    /// <summary>
    /// Сериализует доменное событие в данные для записи.
    /// </summary>
    EventData Serialize(TEvent @event);
}

