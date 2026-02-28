namespace WalletPlatform.Shared.Contracts.Exceptions.Abstract;

/// <summary>
/// Исключение с сообщением, безопасным для отображения клиенту.
/// </summary>
public class ReadableException : Exception
{
    public string? Description { get; set; }

    public ReadableException(string message) : base(message) { }
    public ReadableException(string message, string? description) : base(message) { Description = description; }
    public ReadableException(string message, Exception inner) : base(message, inner) { }

    public ReadableException() : base()
    {
    }
}
