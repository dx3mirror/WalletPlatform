using Microsoft.Extensions.Caching.Distributed;
using WalletPlatform.IdentityService.Application.AppServices.Interfaces;
using WalletPlatform.IdentityService.Application.Handlers.Events.UserProfileUpdated;
using WalletPlatform.IdentityService.Application.Handlers.Queries.GetCurrentUserContactData;
using WalletPlatform.IdentityService.Domain.Aggregates;
using WalletPlatform.Shared.Contracts.Authorization;
using WalletPlatform.Shared.Domain.Events;
using WalletPlatform.Shared.Handlers.Behaviors.Events;
using WalletPlatform.Shared.Handlers.Commands;
using WalletPlatform.Shared.Handlers.CorrelationId;

namespace WalletPlatform.IdentityService.Application.Handlers.Commands.UpdateCurrentUser;

/// <summary>
/// Обновляет профиль текущего пользователя в IdP, поднимает UserProfileUpdated и кладёт событие в IEventMessageProvider.
/// Email при обновлении не меняется; для события берётся текущий email из профиля.
/// </summary>
public sealed class UpdateCurrentUserHandler : ICommandHandler<UpdateCurrentUserCommand, bool>
{
    private readonly IAuthorizationData _authorizationData;
    private readonly IIdentityUserUpdateService _userUpdateService;
    private readonly IIdentityUserReadService _userReadService;
    private readonly IDistributedCache _cache;
    private readonly IEventMessageProvider _eventMessageProvider;
    private readonly ICorrelationIdAccessor _correlationIdAccessor;

    public UpdateCurrentUserHandler(
        IAuthorizationData authorizationData,
        IIdentityUserUpdateService userUpdateService,
        IIdentityUserReadService userReadService,
        IDistributedCache cache,
        IEventMessageProvider eventMessageProvider,
        ICorrelationIdAccessor correlationIdAccessor)
    {
        _authorizationData = authorizationData;
        _userUpdateService = userUpdateService;
        _userReadService = userReadService;
        _cache = cache;
        _eventMessageProvider = eventMessageProvider;
        _correlationIdAccessor = correlationIdAccessor;
    }

    /// <inheritdoc />
    public async Task<bool> Handle(UpdateCurrentUserCommand request, CancellationToken cancellationToken)
    {
        if (!_authorizationData.UserId.HasValue)
        {
            return false;
        }

        Guid userId = _authorizationData.UserId.Value;
        bool success = await _userUpdateService.UpdateCurrentUserAsync(userId, request.Request, cancellationToken);

        if (!success)
        {
            return false;
        }

        await _cache.RemoveAsync(GetCurrentUserContactDataQuery.GetCacheKeyFor(userId), cancellationToken);

        var profile = await _userReadService.GetUserByIdAsync(userId, cancellationToken);
        string email = profile?.Email ?? string.Empty;

        User user = User.RecordProfileUpdated(
            userId,
            email,
            request.Request.FirstName,
            request.Request.LastName,
            request.Request.Nickname,
            request.Request.DateOfBirth,
            request.Request.Sex,
            request.Request.Subscribe,
            request.Request.Patronymic,
            request.Request.HasPatronymic);

        foreach (IDomainEvent domainEvent in user.DomainEvents)
        {
            if (domainEvent is UserProfileUpdated profileUpdated)
            {
                _eventMessageProvider.Add(new UserProfileUpdatedEvent
                {
                    EventId = profileUpdated.MessageId,
                    CorrelationId = _correlationIdAccessor.GetCorrelationId(),
                    UserId = profileUpdated.UserId,
                    Email = profileUpdated.Email,
                    FirstName = profileUpdated.FirstName,
                    LastName = profileUpdated.LastName,
                    Nickname = profileUpdated.Nickname,
                    DateOfBirth = profileUpdated.DateOfBirth,
                    Sex = profileUpdated.Sex,
                    Subscribe = profileUpdated.Subscribe,
                    Patronymic = profileUpdated.Patronymic,
                    HasPatronymic = profileUpdated.HasPatronymic
                });
            }
        }

        return true;
    }
}
