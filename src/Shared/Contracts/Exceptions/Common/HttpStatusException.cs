using System.Net;

namespace WalletPlatform.Shared.Contracts.Exceptions.Common;

/// <summary>
/// Исключение с произвольным HTTP-кодом.
/// </summary>
public class HttpStatusException : Exception
{
    public HttpStatusCode HttpStatusCode { get; set; }

    public HttpStatusException(string message, HttpStatusCode statusCode) : base(message) { HttpStatusCode = statusCode; }
}
