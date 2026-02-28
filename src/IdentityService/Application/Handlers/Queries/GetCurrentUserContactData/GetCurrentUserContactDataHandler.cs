using WalletPlatform.IdentityService.Application.AppServices.Interfaces;
using WalletPlatform.IdentityService.Contracts.Users;
using WalletPlatform.Shared.Handlers.Queries;

namespace WalletPlatform.IdentityService.Application.Handlers.Queries.GetCurrentUserContactData;

/// <summary>
/// Возвращает контактные данные текущего пользователя из IdP.
/// </summary>
public sealed class GetCurrentUserContactDataHandler : IQueryHandler<GetCurrentUserContactDataQuery, UserContactDataResponse?>
{
    private readonly IIdentityUserReadService _userReadService;

    public GetCurrentUserContactDataHandler(IIdentityUserReadService userReadService)
    {
        _userReadService = userReadService;
    }

    /// <inheritdoc />
    public async Task<UserContactDataResponse?> Handle(GetCurrentUserContactDataQuery request, CancellationToken cancellationToken)
    {
        if (!request.UserId.HasValue)
        {
            return null;
        }

        var profile = await _userReadService.GetUserByIdAsync(request.UserId.Value, cancellationToken);
        if (profile == null)
        {
            return null;
        }

        return new UserContactDataResponse
        {
            FirstName = profile.FirstName,
            LastName = profile.LastName,
            Patronymic = profile.Patronymic,
            HasPatronymic = profile.HasPatronymic,
            Email = profile.Email,
            Nickname = profile.Nickname,
            DateOfBirth = profile.DateOfBirth,
            Sex = profile.Sex,
            Subscribe = profile.Subscribe
        };
    }
}
