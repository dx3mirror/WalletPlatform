using System.Text.Json.Serialization;
using WalletPlatform.Shared.Contracts.Contracts.Access.Enums;

namespace WalletPlatform.IdentityService.Contracts.Users;

/// <summary>
/// Тело запроса обновления данных текущего пользователя (профиль, без аватара).
/// Имена свойств заданы явно для надёжной привязки из camelCase JSON.
/// </summary>
public sealed record UpdateCurrentUserRequest
{
    [JsonPropertyName("firstName")]
    public string FirstName { get; init; } = string.Empty;

    [JsonPropertyName("lastName")]
    public string LastName { get; init; } = string.Empty;

    [JsonPropertyName("patronymic")]
    public string? Patronymic { get; init; }

    [JsonPropertyName("hasPatronymic")]
    public bool HasPatronymic { get; init; }

    [JsonPropertyName("nickname")]
    public string? Nickname { get; init; }

    [JsonPropertyName("dateOfBirth")]
    public string? DateOfBirth { get; init; }

    [JsonPropertyName("sex")]
    public SexType? Sex { get; init; }

    [JsonPropertyName("subscribe")]
    public bool Subscribe { get; init; }
}
