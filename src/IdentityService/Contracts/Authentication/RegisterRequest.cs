using WalletPlatform.Shared.Contracts.Contracts.Access.Enums;

namespace WalletPlatform.IdentityService.Contracts.Authentication;

/// <summary>
/// Тело запроса регистрации пользователя.
/// </summary>
/// <remarks>
/// Email и пароль передаются в теле POST /register; пароль не логируется.
/// Подтверждение пароля только на клиенте.
/// </remarks>
/// <param name="Email">Email (логин).</param>
/// <param name="Password">Пароль.</param>
/// <param name="FirstName">Имя.</param>
/// <param name="LastName">Фамилия.</param>
/// <param name="Nickname">Никнейм (необязательно).</param>
/// <param name="DateOfBirth">Дата рождения (необязательно).</param>
/// <param name="Sex">Пол.</param>
/// <param name="Subscribe">Подписка на уведомления.</param>
/// <param name="Patronymic">Отчество (необязательно).</param>
/// <param name="HasPatronymic">Признак наличия отчества.</param>
public sealed record RegisterRequest(
    string Email,
    string Password,
    string FirstName,
    string LastName,
    string? Nickname,
    string? DateOfBirth,
    SexType? Sex,
    bool Subscribe,
    string? Patronymic,
    bool HasPatronymic);
