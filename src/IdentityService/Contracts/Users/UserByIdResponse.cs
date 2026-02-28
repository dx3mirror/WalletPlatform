namespace WalletPlatform.IdentityService.Contracts.Users;

/// <summary>
/// Ответ: пользователь по Id (доступно только Manager).
/// </summary>
public sealed record UserByIdResponse
{
    public Guid UserId { get; init; }
    public string Email { get; init; } = string.Empty;
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string? Patronymic { get; init; }
    public bool HasPatronymic { get; init; }
    /// <summary>Наименование роли (Client, Seller, Manager).</summary>
    public string? RoleName { get; init; }
}
