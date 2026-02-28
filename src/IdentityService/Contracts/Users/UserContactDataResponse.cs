using WalletPlatform.Shared.Contracts.Contracts.Access.Enums;

namespace WalletPlatform.IdentityService.Contracts.Users;

/// <summary>
/// Данные пользователя для страницы профиля: ФИО, email, никнейм, дата рождения, пол, подписки.
/// </summary>
public sealed record UserContactDataResponse
{
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string? Patronymic { get; init; }
    public bool HasPatronymic { get; init; }
    public string Email { get; init; } = string.Empty;
    /// <summary>Никнейм.</summary>
    public string? Nickname { get; init; }
    /// <summary>Дата рождения.</summary>
    public string? DateOfBirth { get; init; }
    /// <summary>Пол (Male = 0, Female = 1).</summary>
    public SexType? Sex { get; init; }
    /// <summary>Подписка на уведомления о скидках и акциях.</summary>
    public bool Subscribe { get; init; }
}
