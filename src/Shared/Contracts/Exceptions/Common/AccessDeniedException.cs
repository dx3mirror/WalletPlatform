namespace WalletPlatform.Shared.Contracts.Exceptions.Common;

/// <summary>
/// Исключение доступа запрещён.
/// </summary>
public class AccessDeniedException : Exception
{
    public AccessDeniedException(string message) : base(message) { }
    public AccessDeniedException(string message, Exception inner) : base(message, inner) { }
}
