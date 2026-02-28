namespace WalletPlatform.Shared.Domain;

/// <summary>
/// Базовая сущность домена.
/// </summary>
public abstract class Entity
{
    /// <summary>
    /// Уникальный идентификатор сущности.
    /// По умолчанию генерируется как NewGuid().
    /// </summary>
    public Guid Id { get; protected set; } = Guid.NewGuid();

    /// <summary>
    /// Момент создания сущности (UTC).
    /// Устанавливается один раз при создании.
    /// </summary>
    public DateTimeOffset CreatedAtUtc { get; protected set; }

    /// <summary>
    /// Момент последнего обновления сущности (UTC).
    /// Null если сущность не изменялась после создания.
    /// </summary>
    public DateTimeOffset? UpdatedAtUtc { get; protected set; }

    /// <summary>
    /// Отметить сущность как изменённую (обновляет UpdatedAtUtc).
    /// </summary>
    protected void MarkUpdated(DateTimeOffset nowUtc)
    {
        UpdatedAtUtc = nowUtc;
    }

    /// <summary>
    /// Инициализирует CreatedAtUtc и UpdatedAtUtc при создании сущности.
    /// Вызывать из фабричного метода или конструктора наследника.
    /// </summary>
    protected void InitializeAudit(DateTimeOffset nowUtc)
    {
        CreatedAtUtc = nowUtc;
        UpdatedAtUtc = nowUtc;
    }

    /// <summary>
    /// Проверяет, является ли сущность "транзиентной" (ещё не сохранённой).
    /// Транзиентная сущность имеет пустой Id.
    /// </summary>
    public bool IsTransient => Id == Guid.Empty;

    /// <summary>
    /// Проверяет равенство сущностей по Id.
    /// Транзиентные сущности сравниваются по ссылке.
    /// </summary>
    protected bool EqualsById(Entity? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        if (other.GetType() != GetType()) return false;
        if (IsTransient || other.IsTransient) return false;
        return Id == other.Id;
    }

    /// <summary>
    /// HashCode по Id для использования в sealed наследниках.
    /// </summary>
    protected int GetIdHashCode() => Id.GetHashCode();
}
