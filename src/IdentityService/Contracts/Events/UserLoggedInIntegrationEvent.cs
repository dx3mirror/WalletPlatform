using WalletPlatform.Shared.Contracts.Events;

namespace WalletPlatform.IdentityService.Contracts.Events;

/// <summary>
/// Интеграционное событие контракта: пользователь вошёл в систему (топик Kafka).
/// </summary>
public sealed record UserLoggedInIntegrationEvent : IntegrationEvent
{
    public override string TopicName => "identity.user.loggedin";

    public Guid UserId { get; init; }
    public string Email { get; init; } = string.Empty;
}
