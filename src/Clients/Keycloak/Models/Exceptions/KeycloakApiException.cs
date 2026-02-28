namespace WalletPlatform.Clients.Keycloak.Models.Exceptions;

/// <summary>
/// Исключение при работе с Keycloak.
/// </summary>
public class KeycloakApiException : Exception
{
    public KeycloakApiException(string? message) : base(message) { }
    public KeycloakApiException(string? message, Exception? innerException) : base(message, innerException) { }

    public KeycloakApiException() : base()
    {
    }
}
