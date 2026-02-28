namespace WalletPlatform.Shared.Domain;

/// <summary>
/// Корень агрегата для Event Sourcing.
/// Состояние восстанавливается из потока событий через Replay.
/// </summary>
/// <typeparam name="TId">Тип идентификатора агрегата (обычно Guid).</typeparam>
/// <typeparam name="TEvent">Базовый тип доменных событий агрегата.</typeparam>
public abstract class StreamAggregateRoot<TId, TEvent>
    where TId : notnull
{
    /// <summary>
    /// Дефолтная capacity для Dictionary (holds, indexes).
    /// Настроена для типичных сценариев (8 элементов без resize).
    /// </summary>
    protected const int DefaultDictionaryCapacity = 8;

    /// <summary>
    /// Дефолтная capacity для HashSet (idempotency keys, reference sets).
    /// </summary>
    protected const int DefaultSetCapacity = 16;

    /// <summary>
    /// Дефолтная capacity для List (child entities, events batch).
    /// </summary>
    protected const int DefaultListCapacity = 8;

    /// <summary>
    /// Идентификатор агрегата.
    /// Устанавливается в When() при обработке первого события.
    /// </summary>
    public TId Id { get; protected set; } = default!;

    /// <summary>
    /// Проверяет, что Id инициализирован (не default).
    /// </summary>
    public bool HasId => !EqualityComparer<TId>.Default.Equals(Id, default!);

    /// <summary>
    /// Текущая подтверждённая версия агрегата (последняя зафиксированная в хранилище).
    /// -1 для пустого (нового) стрима.
    /// </summary>
    public int Version { get; private set; } = -1;

    /// <summary>
    /// Ожидаемая версия для optimistic concurrency при записи.
    /// Равна текущей Version до коммита новых событий.
    /// </summary>
    public int ExpectedVersion => Version;

    /// <summary>
    /// Какая будет версия после фиксации всех uncommitted событий.
    /// </summary>
    public int PendingVersion => Version + _uncommitted.Count;

    /// <summary>
    /// Проверяет, что агрегат новый (версия -1, ни одного события ещё не было).
    /// </summary>
    public bool IsNew => Version == -1 && _uncommitted.Count == 0;

    /// <summary>
    /// Момент создания агрегата (timestamp первого события).
    /// </summary>
    public DateTimeOffset CreatedAtUtc { get; private set; }

    /// <summary>
    /// Момент последнего изменения агрегата (timestamp последнего события).
    /// </summary>
    public DateTimeOffset UpdatedAtUtc { get; private set; }

    /// <summary>
    /// Устанавливает audit timestamps.
    /// </summary>
    protected void SetCreatedAt(DateTimeOffset timestamp)
    {
        CreatedAtUtc = timestamp;
        UpdatedAtUtc = timestamp;
    }

    /// <summary>
    /// Обновляет UpdatedAtUtc.
    /// Вызывается из When() наследника для всех событий.
    /// </summary>
    protected void SetUpdatedAt(DateTimeOffset timestamp)
    {
        UpdatedAtUtc = timestamp;
    }

    private readonly List<TEvent> _uncommitted = new(DefaultListCapacity);

    /// <summary>
    /// Неподтверждённые (новые) события текущей транзакции.
    /// </summary>
    public IReadOnlyCollection<TEvent> UncommittedEvents => _uncommitted;

    /// <summary>
    /// Проверяет, есть ли несохранённые события.
    /// </summary>
    public bool HasUncommittedEvents => _uncommitted.Count > 0;

    /// <summary>
    /// Забрать пачку новых событий и очистить буфер.
    /// </summary>
    public IReadOnlyList<TEvent> DequeueUncommitted()
    {
        if (_uncommitted.Count == 0)
        {
            return [];
        }

        var batch = _uncommitted.ToArray();
        _uncommitted.Clear();
        return batch;
    }

    /// <summary>
    /// Очистить буфер uncommitted событий (откат транзакции).
    /// </summary>
    public void ClearUncommitted()
    {
        _uncommitted.Clear();
    }

    /// <summary>
    /// Реплей истории событий в агрегат.
    /// Применяет события по порядку и устанавливает финальную версию.
    /// </summary>
    /// <param name="history">Последовательность событий в порядке возрастания версии.</param>
    /// <param name="startingVersion">
    /// Версия, от которой начинаем (-1 для пустого стрима,
    /// или версия снапшота, если реплей идёт после него).
    /// </param>
    public void Replay(IEnumerable<TEvent> history, int startingVersion = -1)
    {
        Version = startingVersion;
        foreach (var e in history)
        {
            When(e);
            Version++;
        }
        _uncommitted.Clear();
    }

    /// <summary>
    /// Сгенерировать новое доменное событие:
    /// 1) Применить его к состоянию (When).
    /// 2) Положить в буфер для последующей записи.
    /// </summary>
    protected void Emit(TEvent @event)
    {
        When(@event);
        _uncommitted.Add(@event);
    }

    /// <summary>
    /// Отметить, что N событий успешно зафиксированы в хранилище.
    /// Поднимает подтверждённую версию на committedCount.
    /// </summary>
    public void MarkCommitted(int committedCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(committedCount);
        if (committedCount == 0)
        {
            return;
        }
        Version += committedCount;
    }

    /// <summary>
    /// Полиморфное применение события к состоянию агрегата.
    /// Реализуется в конкретном агрегате (switch по типам событий).
    /// </summary>
    protected abstract void When(TEvent @event);

    /// <summary>
    /// Проверяет равенство агрегатов по Id.
    /// Новые агрегаты (без Id) сравниваются по ссылке.
    /// </summary>
    protected bool EqualsById(StreamAggregateRoot<TId, TEvent>? other)
    {
        if (other is null)
        {
            return false;
        }
        if (!ReferenceEquals(this, other))
        {
            return false;
        }
        if (other.GetType() != GetType())
        {
            return false;
        }
        if (!HasId || !other.HasId)
        {
            return false;
        }
        return EqualityComparer<TId>.Default.Equals(Id, other.Id);
    }

    /// <summary>
    /// HashCode по Id для использования в sealed наследниках.
    /// </summary>
    protected int GetIdHashCode() => Id?.GetHashCode() ?? 0;
}
