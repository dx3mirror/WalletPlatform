namespace WalletPlatform.Shared.Domain.Exceptions;

/// <summary>
/// Базовое исключение доменного уровня (для удобного catch и унификации обработки).
/// </summary>
public abstract class DomainException : Exception
{
    protected DomainException() { }
    protected DomainException(string message) : base(message) { }
    protected DomainException(string message, Exception innerException) : base(message, innerException) { }
}

/// <summary>
/// Исключение для невалидных аргументов на уровне домена.
/// </summary>
public sealed class DomainArgumentException : DomainException
{
    public DomainArgumentException() { }
    public DomainArgumentException(string message) : base(message) { }
    public DomainArgumentException(string message, Exception innerException) : base(message, innerException) { }
}

/// <summary>
/// Исключение для нарушения бизнес-инварианта.
/// </summary>
public sealed class DomainInvariantException : DomainException
{
    public DomainInvariantException() { }
    public DomainInvariantException(string message) : base(message) { }
    public DomainInvariantException(string message, Exception innerException) : base(message, innerException) { }
}

/// <summary>
/// Исключение для недопустимой операции в текущем состоянии.
/// </summary>
public sealed class DomainStateException : DomainException
{
    public DomainStateException() { }
    public DomainStateException(string message) : base(message) { }
    public DomainStateException(string message, Exception innerException) : base(message, innerException) { }
}

/// <summary>
/// Исключение когда сущность не найдена.
/// </summary>
public sealed class EntityNotFoundException : DomainException
{
    public string? EntityType { get; }
    public object? EntityId { get; }

    public EntityNotFoundException() { }
    public EntityNotFoundException(string message) : base(message) { }
    public EntityNotFoundException(string message, Exception innerException) : base(message, innerException) { }
    
    public EntityNotFoundException(string entityType, object id) 
        : base($"{entityType} with id '{id}' was not found.")
    {
        EntityType = entityType;
        EntityId = id;
    }
}
