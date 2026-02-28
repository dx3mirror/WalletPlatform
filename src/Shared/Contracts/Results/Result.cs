using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace WalletPlatform.Shared.Contracts.Results;

/// <summary>
/// Результат операции без данных.
/// </summary>
public readonly struct Result
{
    private readonly Error? _error;

    public bool IsSuccess => _error is null;
    public bool IsFailure => _error is not null;
    public Error Error => _error ?? throw new InvalidOperationException("Result is success, no error available.");

    private Result(Error? error) => _error = error;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Result Success() => new(null);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Result Failure(Error error) => new(error);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Result Failure(string code, string message) => new(new Error(code, message));

    public static implicit operator Result(Error error) => Failure(error);

    /// <summary>
    /// Выполняет действие при успехе.
    /// </summary>
    public Result OnSuccess(Action action)
    {
        if (IsSuccess)
        {
            action();
        }
        return this;
    }

    /// <summary>
    /// Выполняет действие при ошибке.
    /// </summary>
    public Result OnFailure(Action<Error> action)
    {
        if (IsFailure)
        {
            action(_error!.Value);
        }
        return this;
    }
}

/// <summary>
/// Результат операции с данными.
/// </summary>
/// <typeparam name="T">Тип данных.</typeparam>
public readonly struct Result<T>
{
    private readonly T? _value;
    private readonly Error? _error;

    [MemberNotNullWhen(true, nameof(_value))]
    public bool IsSuccess => _error is null;
    public bool IsFailure => _error is not null;

    public T Value => IsSuccess ? _value : throw new InvalidOperationException($"Result is failure: {_error}");
    public Error Error => _error ?? throw new InvalidOperationException("Result is success, no error available.");

    private Result(T? value, Error? error)
    {
        _value = value;
        _error = error;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Result<T> Success(T value) => new(value, null);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Result<T> Failure(Error error) => new(default, error);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Result<T> Failure(string code, string message) => new(default, new Error(code, message));

    public static implicit operator Result<T>(T value) => Success(value);
    public static implicit operator Result<T>(Error error) => Failure(error);

    /// <summary>
    /// Преобразует значение при успехе.
    /// </summary>
    public Result<TNew> Map<TNew>(Func<T, TNew> mapper)
        => IsSuccess ? Result<TNew>.Success(mapper(_value)) : Result<TNew>.Failure(_error!.Value);

    /// <summary>
    /// Преобразует в другой Result при успехе.
    /// </summary>
    public Result<TNew> Bind<TNew>(Func<T, Result<TNew>> binder)
        => IsSuccess ? binder(_value) : Result<TNew>.Failure(_error!.Value);

    /// <summary>
    /// Возвращает значение или default при ошибке.
    /// </summary>
    public T? GetValueOrDefault() => _value;

    /// <summary>
    /// Возвращает значение или fallback при ошибке.
    /// </summary>
    public T GetValueOrDefault(T fallback) => IsSuccess ? _value : fallback;

    /// <summary>
    /// Пытается получить значение.
    /// </summary>
    public bool TryGetValue([MaybeNullWhen(false)] out T value)
    {
        value = _value;
        return IsSuccess;
    }

    /// <summary>
    /// Выполняет действие при успехе.
    /// </summary>
    public Result<T> OnSuccess(Action<T> action)
    {
        if (IsSuccess)
        {
            action(_value);
        }
        return this;
    }

    /// <summary>
    /// Выполняет действие при ошибке.
    /// </summary>
    public Result<T> OnFailure(Action<Error> action)
    {
        if (IsFailure)
        {
            action(_error!.Value);
        }
        return this;
    }
}

/// <summary>
/// Ошибка.
/// </summary>
/// <param name="Code">Код ошибки.</param>
/// <param name="Message">Сообщение.</param>
public readonly record struct Error(string Code, string Message)
{
    public override string ToString() => $"[{Code}] {Message}";

    // Стандартные ошибки
    public static Error NotFound(string entity, object id) => new("NOT_FOUND", $"{entity} with id '{id}' not found.");
    public static Error Validation(string message) => new("VALIDATION_ERROR", message);
    public static Error Conflict(string message) => new("CONFLICT", message);
    public static Error Unauthorized(string message = "Unauthorized") => new("UNAUTHORIZED", message);
    public static Error Forbidden(string message = "Forbidden") => new("FORBIDDEN", message);
    public static Error Internal(string message) => new("INTERNAL_ERROR", message);
}
