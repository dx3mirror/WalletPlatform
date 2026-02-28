using WalletPlatform.Shared.Contracts.Contracts.Access.Enums;
using WalletPlatform.Shared.Contracts.Events;

namespace WalletPlatform.IdentityService.Contracts.Events;

/// <summary>
/// Интеграционное событие контракта: профиль пользователя обновлён (топик Kafka).
/// </summary>
public sealed record UserProfileUpdatedIntegrationEvent : IntegrationEvent
{
    public override string TopicName => "identity.user.profile-updated";

    public Guid UserId { get; init; }
    public string Email { get; init; } = string.Empty;
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string? Nickname { get; init; }
    public string? DateOfBirth { get; init; }
    public SexType? Sex { get; init; }
    public bool Subscribe { get; init; }
    public string? Patronymic { get; init; }
    public bool HasPatronymic { get; init; }
}
