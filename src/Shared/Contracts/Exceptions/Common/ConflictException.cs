using WalletPlatform.Shared.Contracts.Exceptions.Abstract;

namespace WalletPlatform.Shared.Contracts.Exceptions.Common;

/// <summary>
/// Исключение конфликта (например, дубликат).
/// </summary>
public class ConflictException : ReadableException
{
    public string? Url { get; set; }

    public ConflictException(string message) : base(message) { }
    public ConflictException(string message, string? description, string? url) : base(message, description) { Url = url; }
}
