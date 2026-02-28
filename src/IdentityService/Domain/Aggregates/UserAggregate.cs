using WalletPlatform.Shared.Contracts.Contracts.Access.Enums;
using WalletPlatform.Shared.Domain;
using WalletPlatform.Shared.Domain.Events;

namespace WalletPlatform.IdentityService.Domain.Aggregates;

/// <summary>
/// Пользователь в домене IdentityService (отражение данных из Keycloak/источника истины).
/// </summary>
public sealed class User : AggregateRoot
{
    /// <summary>Email (логин).</summary>
    public string Email { get; init; } = "";

    /// <summary>Подтверждён ли email.</summary>
    public bool EmailVerified { get; init; }

    /// <summary>Роль по умолчанию при создании — Client.</summary>
    public RoleTypes RoleType { get; init; } = RoleTypes.Client;

    /// <summary>Имя.</summary>
    public string FirstName { get; init; } = "";

    /// <summary>Фамилия.</summary>
    public string LastName { get; init; } = "";

    /// <summary>Никнейм (необязательно).</summary>
    public string? Nickname { get; init; }

    /// <summary>Дата рождения (необязательно).</summary>
    public string? DateOfBirth { get; init; }

    /// <summary>Пол.</summary>
    public SexType? Sex { get; init; }

    /// <summary>Подписка на уведомления.</summary>
    public bool Subscribe { get; init; }

    /// <summary>Отчество (если есть).</summary>
    public string? Patronymic { get; init; }

    /// <summary>Признак наличия отчества.</summary>
    public bool HasPatronymic { get; init; }

    /// <summary>
    /// Создаёт агрегат пользователя по идентификатору, email и данным профиля и поднимает UserCreated.
    /// Роль по умолчанию — Client.
    /// </summary>
    public static User Create(
        Guid id,
        string email,
        bool emailVerified = false,
        RoleTypes? roleType = null,
        string firstName = "",
        string lastName = "",
        string? nickname = null,
        string? dateOfBirth = null,
        SexType? sex = null,
        bool subscribe = false,
        string? patronymic = null,
        bool hasPatronymic = false)
    {
        var role = roleType ?? RoleTypes.Client;
        var user = new User
        {
            Id = id,
            Email = email ?? "",
            EmailVerified = emailVerified,
            RoleType = role,
            FirstName = firstName ?? "",
            LastName = lastName ?? "",
            Nickname = nickname,
            DateOfBirth = dateOfBirth,
            Sex = sex,
            Subscribe = subscribe,
            Patronymic = patronymic,
            HasPatronymic = hasPatronymic
        };

        user.InitializeAudit(DateTimeOffset.UtcNow);
        user.AddDomainEvent(new UserCreated
        {
            UserId = id,
            Email = user.Email,
            RoleId = role.Id ?? role.Name ?? "Client",
            FirstName = user.FirstName,
            LastName = user.LastName,
            Nickname = user.Nickname,
            DateOfBirth = user.DateOfBirth,
            Sex = user.Sex,
            Subscribe = user.Subscribe,
            Patronymic = user.Patronymic,
            HasPatronymic = user.HasPatronymic
        });

        return user;
    }

    /// <summary>
    /// Фиксирует вход пользователя и поднимает.
    /// </summary>
    public static User RecordLogin(Guid id, string email)
    {
        var user = new User
        {
            Id = id,
            Email = email ?? "",
            EmailVerified = false
        };

        user.InitializeAudit(DateTimeOffset.UtcNow);
        user.AddDomainEvent(new UserLoggedIn
        {
            UserId = id,
            Email = user.Email
        });

        return user;
    }

    /// <summary>
    /// Фиксирует обновление профиля пользователя и поднимает UserProfileUpdated.
    /// </summary>
    public static User RecordProfileUpdated(
        Guid id,
        string email,
        string firstName,
        string lastName,
        string? nickname,
        string? dateOfBirth,
        SexType? sex,
        bool subscribe,
        string? patronymic,
        bool hasPatronymic)
    {
        var user = new User
        {
            Id = id,
            Email = email ?? "",
            FirstName = firstName ?? "",
            LastName = lastName ?? "",
            Nickname = nickname,
            DateOfBirth = dateOfBirth,
            Sex = sex,
            Subscribe = subscribe,
            Patronymic = patronymic,
            HasPatronymic = hasPatronymic
        };

        user.InitializeAudit(DateTimeOffset.UtcNow);
        user.AddDomainEvent(new UserProfileUpdated
        {
            UserId = id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Nickname = user.Nickname,
            DateOfBirth = user.DateOfBirth,
            Sex = user.Sex,
            Subscribe = user.Subscribe,
            Patronymic = user.Patronymic,
            HasPatronymic = user.HasPatronymic
        });

        return user;
    }
}
