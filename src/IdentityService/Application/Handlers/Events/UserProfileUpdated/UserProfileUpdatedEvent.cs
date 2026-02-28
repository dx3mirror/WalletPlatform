using WalletPlatform.Shared.Contracts.Contracts.Access.Enums;
using WalletPlatform.Shared.Handlers.Events;

namespace WalletPlatform.IdentityService.Application.Handlers.Events.UserProfileUpdated;

/// <summary>
/// Событие приложения: профиль пользователя обновлён (маппинг из доменного UserProfileUpdated).
/// </summary>
public sealed record UserProfileUpdatedEvent : EventBase
{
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
