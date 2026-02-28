using WalletPlatform.Shared.Contracts.Exceptions.Abstract;

namespace WalletPlatform.Shared.Contracts.Exceptions.Common;

/// <summary>
/// Исключение перенаправления.
/// </summary>
public class RedirectException : ReadableException
{
    public string? RedirectUrl { get; set; }

    public RedirectException(string message) : base(message) { }
    public RedirectException(string message, string? redirectUrl) : base(message) { RedirectUrl = redirectUrl; }
}
