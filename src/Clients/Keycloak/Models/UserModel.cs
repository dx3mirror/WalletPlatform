using WalletPlatform.Shared.Contracts.Authorization;

namespace WalletPlatform.Clients.Keycloak.Models;

/// <summary>
/// Модель пользователя (логин, пароль, почта, роль).
/// </summary>
public class UserModel
{
    public string? Login { get; set; }
    public string? Password { get; set; }
    public string? Email { get; set; }
    public Role Role { get; set; }
}
