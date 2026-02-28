namespace WalletPlatform.Shared.Domain.Events;

/// <summary>
/// Доменное событие: пользователь вошёл в систему.
/// </summary>
public sealed record UserLoggedIn : DomainEvent
{
    public Guid UserId { get; init; }
    public string Email { get; init; } = string.Empty;
}
