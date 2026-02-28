using WalletPlatform.Shared.Handlers.Events;

namespace WalletPlatform.IdentityService.Application.Handlers.Events.UserLoggedIn;

/// <summary>
/// Интеграционное событие: пользователь вошёл в систему (маппинг из доменного UserLoggedIn).
/// </summary>
public sealed record UserLoggedInEvent : EventBase
{
    public Guid UserId { get; init; }
    public string Email { get; init; } = string.Empty;
}
