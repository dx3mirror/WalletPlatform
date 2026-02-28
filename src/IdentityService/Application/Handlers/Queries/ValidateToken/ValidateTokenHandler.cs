using WalletPlatform.Clients.Keycloak.Models;
using WalletPlatform.IdentityService.Application.AppServices.Interfaces;
using WalletPlatform.Shared.Handlers.Queries;

namespace WalletPlatform.IdentityService.Application.Handlers.Queries.ValidateToken;

/// <summary>
/// Обработчик запроса валидации токена.
/// </summary>
public sealed class ValidateTokenHandler : IQueryHandler<ValidateTokenQuery, KeycloakIntrospectionResultModel>
{
    private readonly IIdentityAuthenticationService _authService;

    public ValidateTokenHandler(IIdentityAuthenticationService authService)
    {
        _authService = authService;
    }

    /// <inheritdoc />
    public Task<KeycloakIntrospectionResultModel> Handle(ValidateTokenQuery request, CancellationToken cancellationToken)
        => _authService.ValidateTokenAsync(request.Token, cancellationToken);
}
