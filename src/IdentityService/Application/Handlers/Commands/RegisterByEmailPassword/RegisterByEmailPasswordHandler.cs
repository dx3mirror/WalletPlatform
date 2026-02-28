using WalletPlatform.Clients.Keycloak.Models;
using WalletPlatform.IdentityService.Application.AppServices.Interfaces;
using WalletPlatform.IdentityService.Application.Handlers.Events.UserCreated;
using WalletPlatform.IdentityService.Domain.Aggregates;
using WalletPlatform.Shared.Domain.Events;
using WalletPlatform.Shared.Handlers.Behaviors.Events;
using WalletPlatform.Shared.Handlers.Commands;
using WalletPlatform.Shared.Handlers.CorrelationId;

namespace WalletPlatform.IdentityService.Application.Handlers.Commands.RegisterByEmailPassword;

/// <summary>
/// Обработчик команды регистрации по email и паролю.
/// </summary>
/// <remarks>
/// После регистрации в IdP создаёт UserAggregate, поднимает UserCreated и кладёт IEvent в IEventMessageProvider для последующей отправки в IEventHandler.
/// </remarks>
public sealed class RegisterByEmailPasswordHandler : ICommandHandler<RegisterByEmailPasswordCommand, KeycloakTokenModel?>
{
    private readonly IIdentityAuthenticationService _authService;
    private readonly IEventMessageProvider _eventMessageProvider;
    private readonly ICorrelationIdAccessor _correlationIdAccessor;

    public RegisterByEmailPasswordHandler(
        IIdentityAuthenticationService authService,
        IEventMessageProvider eventMessageProvider,
        ICorrelationIdAccessor correlationIdAccessor)
    {
        _authService = authService;
        _eventMessageProvider = eventMessageProvider;
        _correlationIdAccessor = correlationIdAccessor;
    }

    /// <inheritdoc />
    public async Task<KeycloakTokenModel?> Handle(RegisterByEmailPasswordCommand request, CancellationToken cancellationToken)
    {
        KeycloakRegistrationResultModel? result = await _authService.RegisterByEmailPasswordAsync(
            request.Email,
            request.Password,
            request.FirstName,
            request.LastName,
            request.Nickname,
            request.DateOfBirth,
            request.Sex,
            request.Subscribe,
            request.Patronymic,
            request.HasPatronymic,
            cancellationToken);

        if (result is null)
        {
            return null;
        }

        if (Guid.TryParse(result.UserId, out Guid userId))
        {
            User user = User.Create(
                userId,
                request.Email,
                emailVerified: false,
                roleType: null,
                request.FirstName,
                request.LastName,
                request.Nickname,
                request.DateOfBirth,
                request.Sex,
                request.Subscribe,
                request.Patronymic,
                request.HasPatronymic);

            foreach (var domainEvent in user.DomainEvents)
            {
                if (domainEvent is UserCreated userCreated)
                {
                    _eventMessageProvider.Add(new UserCreatedEvent
                    {
                        EventId = userCreated.MessageId,
                        CorrelationId = _correlationIdAccessor.GetCorrelationId(),
                        UserId = userCreated.UserId,
                        Email = userCreated.Email,
                        RoleId = userCreated.RoleId,
                        FirstName = userCreated.FirstName,
                        LastName = userCreated.LastName,
                        Nickname = userCreated.Nickname,
                        DateOfBirth = userCreated.DateOfBirth,
                        Sex = userCreated.Sex,
                        Subscribe = userCreated.Subscribe,
                        Patronymic = userCreated.Patronymic,
                        HasPatronymic = userCreated.HasPatronymic
                    });
                }
            }
        }

        return result.Tokens;
    }
}
