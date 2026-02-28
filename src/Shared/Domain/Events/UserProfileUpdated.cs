using WalletPlatform.Shared.Contracts.Contracts.Access.Enums;

namespace WalletPlatform.Shared.Domain.Events;

/// <summary>
/// Доменное событие: профиль пользователя обновлён.
/// </summary>
public sealed record UserProfileUpdated : DomainEvent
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
