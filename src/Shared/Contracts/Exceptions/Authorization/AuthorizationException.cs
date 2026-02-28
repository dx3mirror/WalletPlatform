namespace WalletPlatform.Shared.Contracts.Exceptions.Authorization;

/// <summary>
/// Исключение авторизации.
/// </summary>
public class AuthorizationException : Exception
{
    public AuthorizationException(string message) : base(message) { }
    public AuthorizationException(string message, Exception inner) : base(message, inner) { }

    public AuthorizationException() : base()
    {
    }
}
