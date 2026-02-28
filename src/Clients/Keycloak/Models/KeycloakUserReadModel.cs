using WalletPlatform.Shared.Contracts.Contracts.Access.Enums;

namespace WalletPlatform.Clients.Keycloak.Models;

/// <summary>
/// Единая read-модель пользователя из Keycloak с полными данными (источник истины).
/// Все данные пользователя, читаемые из Keycloak Admin API, представлены здесь.
/// </summary>
public sealed class KeycloakUserReadModel
{
    public Guid UserId { get; init; }
    public string Email { get; init; } = string.Empty;
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string? Patronymic { get; init; }
    public bool HasPatronymic { get; init; }
    /// <summary>Наименование роли из realm (Client, Seller, Manager).</summary>
    public string? RoleName { get; init; }
    /// <summary>Никнейм (атрибут Keycloak).</summary>
    public string? Nickname { get; init; }
    /// <summary>Дата рождения (атрибут Keycloak).</summary>
    public string? DateOfBirth { get; init; }
    /// <summary>Пол (атрибут Keycloak: Male/Female).</summary>
    public SexType? Sex { get; init; }
    /// <summary>Подписка на уведомления (атрибут Keycloak).</summary>
    public bool Subscribe { get; init; }
}
