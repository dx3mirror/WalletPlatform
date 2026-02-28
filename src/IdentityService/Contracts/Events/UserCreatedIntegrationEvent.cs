using WalletPlatform.Shared.Contracts.Contracts.Access.Enums;
using WalletPlatform.Shared.Contracts.Events;

namespace WalletPlatform.IdentityService.Contracts.Events;

/// <summary>
/// Интеграционное событие контракта: пользователь создан (топик Kafka).
/// </summary>
public sealed record UserCreatedIntegrationEvent : IntegrationEvent
{
    public override string TopicName => "identity.user.created";

    public Guid UserId { get; init; }
    public string Email { get; init; } = string.Empty;
    public string RoleId { get; init; } = string.Empty;
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string? Nickname { get; init; }
    public string? DateOfBirth { get; init; }
    public SexType? Sex { get; init; }
    public bool Subscribe { get; init; }
    public string? Patronymic { get; init; }
    public bool HasPatronymic { get; init; }
}
