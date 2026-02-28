using WalletPlatform.Shared.Handlers.Events;

namespace WalletPlatform.Shared.Handlers.Behaviors.Events;

/// <summary>
/// Провайдер событий (очередь событий в рамках обработки команды).
/// </summary>
public interface IEventMessageProvider
{
    /// <summary>
    /// Добавить событие в очередь.
    /// </summary>
    void Add(IEvent @event);

    /// <summary>
    /// Возвращает событие из очереди.
    /// </summary>
    IEvent? Get();
}
