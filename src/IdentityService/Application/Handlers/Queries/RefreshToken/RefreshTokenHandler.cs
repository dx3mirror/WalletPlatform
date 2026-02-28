using WalletPlatform.Clients.Keycloak.Models;
using WalletPlatform.IdentityService.Application.AppServices.Interfaces;
using WalletPlatform.Shared.Handlers.Queries;

namespace WalletPlatform.IdentityService.Application.Handlers.Queries.RefreshToken;

/// <summary>
/// Обработчик запроса обновления токенов.
/// </summary>
public sealed class RefreshTokenHandler : IQueryHandler<RefreshTokenQuery, KeycloakTokenModel?>
{
    private readonly IIdentityAuthenticationService _authService;

    public RefreshTokenHandler(IIdentityAuthenticationService authService)
    {
        _authService = authService;
    }

    /// <inheritdoc />
    public Task<KeycloakTokenModel?> Handle(RefreshTokenQuery request, CancellationToken cancellationToken)
        => _authService.RefreshTokenAsync(request.RefreshToken, cancellationToken);
}
