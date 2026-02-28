using WalletPlatform.Shared.Domain.Events;

namespace WalletPlatform.Shared.Domain;

/// <summary>
/// Корень агрегата для state-based persistence.
/// </summary>
public abstract class AggregateRoot : Entity
{
    /// <summary>
    /// Дефолтная capacity для внутренних коллекций агрегатов.
    /// Наследуется в конкретных агрегатах для оптимизации памяти.
    /// </summary>
    protected const int DefaultCollectionCapacity = 4;

    /// <summary>
    /// Версия агрегата для optimistic concurrency.
    /// Инкрементируется при каждом изменении (в репозитории или при сохранении).
    /// </summary>
    public long Version { get; protected set; }

    // Буфер доменных событий для публикации после коммита.
    private List<IDomainEvent>? _domainEvents;

    /// <summary>
    /// Коллекция доменных событий, накопленных агрегатом.
    /// Публикуются после успешного сохранения.
    /// </summary>
    public IReadOnlyCollection<IDomainEvent> DomainEvents =>
        (IReadOnlyCollection<IDomainEvent>?) _domainEvents ?? [];

    /// <summary>
    /// Добавить доменное событие для последующей публикации.
    /// </summary>
    protected void AddDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents ??= new List<IDomainEvent>(DefaultCollectionCapacity);
        _domainEvents.Add(domainEvent);
    }

    /// <summary>
    /// Удалить доменное событие из очереди (если нужно отменить до публикации).
    /// </summary>
    protected void RemoveDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents?.Remove(domainEvent);
    }

    /// <summary>
    /// Очистить все накопленные доменные события.
    /// Вызывается после успешной публикации.
    /// </summary>
    public void ClearDomainEvents()
    {
        _domainEvents?.Clear();
    }

    /// <summary>
    /// Забрать и очистить доменные события (для репозитория/unit of work).
    /// </summary>
    public IReadOnlyList<IDomainEvent> DequeueDomainEvents()
    {
        if (_domainEvents is null || _domainEvents.Count == 0)
        {
            return [];
        }

        var events = _domainEvents.ToArray();
        _domainEvents.Clear();
        return events;
    }

    /// <summary>
    /// Инкрементировать версию при изменении агрегата.
    /// Обычно вызывается репозиторием после успешного сохранения.
    /// </summary>
    public void IncrementVersion()
    {
        Version++;
    }

    /// <summary>
    /// Установить версию (для гидрации из БД).
    /// </summary>
    protected void SetVersion(long version)
    {
        Version = version;
    }
}
