namespace WalletPlatform.Shared.Contracts.Exceptions;

/// <summary>
/// Сущность не найдена.
/// </summary>
public class NotFoundException : Exception
{
    public NotFoundException()
    {
    }

    public NotFoundException(string message) : base(message)
    {
    }

    public NotFoundException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
