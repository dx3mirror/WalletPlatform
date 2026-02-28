using WalletPlatform.Shared.Contracts.Contracts.Access.Enums;
using WalletPlatform.Shared.Handlers.Events;

namespace WalletPlatform.IdentityService.Application.Handlers.Events.UserCreated;

/// <summary>
/// Интеграционное событие: пользователь создан (маппинг из доменного UserCreated).
/// Публикуется через IEventMessageProvider после регистрации; обрабатывается IEventHandler.
/// </summary>
public sealed record UserCreatedEvent : EventBase
{
    /// <summary>
    /// Идентификатор пользователя (из IdP).
    /// </summary>
    public Guid UserId { get; init; }

    /// <summary>
    /// Email пользователя на момент создания.
    /// </summary>
    public string Email { get; init; } = string.Empty;

    /// <summary>
    /// Идентификатор роли (Client, Seller, Manager).
    /// </summary>
    public string RoleId { get; init; } = string.Empty;

    /// <summary>
    /// Имя.
    /// </summary>
    public string FirstName { get; init; } = string.Empty;

    /// <summary>
    /// Фамилия.
    /// </summary>
    public string LastName { get; init; } = string.Empty;

    /// <summary>
    /// Никнейм (необязательно).
    /// </summary>
    public string? Nickname { get; init; }

    /// <summary>
    /// Дата рождения (необязательно).
    /// </summary>
    public string? DateOfBirth { get; init; }

    /// <summary>
    /// Пол.
    /// </summary>
    public SexType? Sex { get; init; }

    /// <summary>
    /// Подписка на уведомления.
    /// </summary>
    public bool Subscribe { get; init; }

    /// <summary>
    /// Отчество (если есть).
    /// </summary>
    public string? Patronymic { get; init; }

    /// <summary>
    /// Признак наличия отчества.
    /// </summary>
    public bool HasPatronymic { get; init; }
}
