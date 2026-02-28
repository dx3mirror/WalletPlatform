using WalletPlatform.Shared.Handlers.Events;

namespace WalletPlatform.Shared.Handlers.Behaviors.Events;

/// <summary>
/// Scoped очередь событий, накопленных при выполнении команды. Дренируется в EventSendingBehavior.
/// </summary>
public sealed class EventMessageProvider : IEventMessageProvider
{
    private readonly Queue<IEvent> _queue = new();

    public void Add(IEvent @event)
    {
        _queue.Enqueue(@event);
    }

    public IEvent? Get()
    {
        return _queue.TryDequeue(out var e) ? e : null;
    }
}
