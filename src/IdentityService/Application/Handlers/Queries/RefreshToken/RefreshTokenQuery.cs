using WalletPlatform.Clients.Keycloak.Models;
using WalletPlatform.Shared.Handlers.Queries;

namespace WalletPlatform.IdentityService.Application.Handlers.Queries.RefreshToken;

/// <summary>
/// Запрос обновления токенов по refresh token.
/// </summary>
public sealed record RefreshTokenQuery(string RefreshToken) : IQuery<KeycloakTokenModel?>;
