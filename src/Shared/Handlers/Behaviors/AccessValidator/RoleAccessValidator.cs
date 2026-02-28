using MediatR;
using WalletPlatform.Shared.Contracts.Contracts.Access.Enums;
using WalletPlatform.Shared.Contracts.Exceptions.Common;
using WalletPlatform.Shared.Contracts.Utilities.Helpers.Access;

namespace WalletPlatform.Shared.Handlers.Behaviors.AccessValidator;

/// <summary>
/// Базовый валидатор доступа по ролям.
/// </summary>
public abstract class RoleAccessValidator<TRequest> : IAccessValidatorHandler<TRequest>
    where TRequest : IBaseRequest
{
    /// <inheritdoc />
    public abstract Task ValidateAsync(TRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// Проверяет, что у пользователя есть одна из разрешённых ролей. Иначе — AccessDeniedException.
    /// </summary>
    protected static void ValidateRole(IReadOnlyCollection<RoleTypes> userRoles, string operation, params RoleTypes[] allowedRoles)
    {
        if (userRoles == null || allowedRoles == null || allowedRoles.Length == 0)
        {
            return;
        }

        var allowedIds = new HashSet<string?>(allowedRoles.Select(r => r.Id), StringComparer.OrdinalIgnoreCase);
        if (userRoles.Any(ur => ur.Id != null && allowedIds.Contains(ur.Id)))
        {
            return;
        }

        throw new AccessDeniedException(RoleTypeHelper.GetAccessDeniedErrorText(operation, allowedRoles));
    }
}
