using WalletPlatform.Shared.Contracts.Contracts.Access.Enums;

namespace WalletPlatform.IdentityService.Contracts.Users;

/// <summary>
/// Профиль пользователя (данные из IdP через сервис приложения).
/// </summary>
public sealed record UserProfileDto
{
    public Guid UserId { get; init; }
    public string Email { get; init; } = string.Empty;
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string? Patronymic { get; init; }
    public bool HasPatronymic { get; init; }
    /// <summary>Наименование роли (Client, Seller, Manager).</summary>
    public string? RoleName { get; init; }
    /// <summary>Никнейм.</summary>
    public string? Nickname { get; init; }
    /// <summary>Дата рождения.</summary>
    public string? DateOfBirth { get; init; }
    /// <summary>Пол.</summary>
    public SexType? Sex { get; init; }
    /// <summary>Подписка на уведомления.</summary>
    public bool Subscribe { get; init; }
}
