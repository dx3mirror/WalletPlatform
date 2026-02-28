using WalletPlatform.Clients.Keycloak.Models;
using WalletPlatform.Shared.Handlers.Queries;

namespace WalletPlatform.IdentityService.Application.Handlers.Queries.ValidateToken;

/// <summary>
/// Запрос валидации токена через Keycloak introspection.
/// </summary>
public sealed record ValidateTokenQuery(string Token) : IQuery<KeycloakIntrospectionResultModel>;
