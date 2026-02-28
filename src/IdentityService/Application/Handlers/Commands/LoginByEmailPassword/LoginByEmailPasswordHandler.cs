using System.IdentityModel.Tokens.Jwt;
using WalletPlatform.Clients.Keycloak.Models;
using WalletPlatform.IdentityService.Application.AppServices.Interfaces;
using WalletPlatform.IdentityService.Application.Handlers.Events.UserLoggedIn;
using WalletPlatform.IdentityService.Domain.Aggregates;
using WalletPlatform.Shared.Domain.Events;
using WalletPlatform.Shared.Handlers.Behaviors.Events;
using WalletPlatform.Shared.Handlers.Commands;
using WalletPlatform.Shared.Handlers.CorrelationId;

namespace WalletPlatform.IdentityService.Application.Handlers.Commands.LoginByEmailPassword;

/// <summary>
/// Обработчик входа: авторизация в Keycloak, UserId из JWT (sub), User.RecordLogin, маппинг в IEvent в провайдер (публикация — EventSendingBehavior).
/// </summary>
public sealed class LoginByEmailPasswordHandler : ICommandHandler<LoginByEmailPasswordCommand, KeycloakTokenModel?>
{
    private static readonly JwtSecurityTokenHandler JwtHandler = new();

    private readonly IIdentityAuthenticationService _authService;
    private readonly IEventMessageProvider _eventMessageProvider;
    private readonly ICorrelationIdAccessor _correlationIdAccessor;

    public LoginByEmailPasswordHandler(
        IIdentityAuthenticationService authService,
        IEventMessageProvider eventMessageProvider,
        ICorrelationIdAccessor correlationIdAccessor)
    {
        _authService = authService;
        _eventMessageProvider = eventMessageProvider;
        _correlationIdAccessor = correlationIdAccessor;
    }

    /// <inheritdoc />
    public async Task<KeycloakTokenModel?> Handle(LoginByEmailPasswordCommand request, CancellationToken cancellationToken)
    {
        KeycloakTokenModel? tokens = await _authService.LoginByEmailPasswordAsync(
            request.Email,
            request.Password,
            cancellationToken);

        if (tokens is null || string.IsNullOrEmpty(tokens.AccessToken))
        {
            return null;
        }

        string? userIdClaim = TryGetSubjectFromJwt(tokens.AccessToken);
        if (!string.IsNullOrEmpty(userIdClaim) && Guid.TryParse(userIdClaim, out Guid userId))
        {
            User user = User.RecordLogin(userId, request.Email);

            foreach (var domainEvent in user.DomainEvents)
            {
                if (domainEvent is UserLoggedIn loggedIn)
                {
                    _eventMessageProvider.Add(new UserLoggedInEvent
                    {
                        EventId = loggedIn.MessageId,
                        CorrelationId = _correlationIdAccessor.GetCorrelationId(),
                        UserId = loggedIn.UserId,
                        Email = loggedIn.Email
                    });
                }
            }
        }

        return tokens;
    }

    private static string? TryGetSubjectFromJwt(string accessToken)
    {
        if (!JwtHandler.CanReadToken(accessToken))
        {
            return null;
        }

        JwtSecurityToken? jwt = JwtHandler.ReadJwtToken(accessToken);
        return jwt?.Claims.FirstOrDefault(c => c.Type == "sub")?.Value;
    }
}
