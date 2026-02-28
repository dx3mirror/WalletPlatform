using FluentValidation;

namespace WalletPlatform.IdentityService.Application.Handlers.Queries.RefreshToken;

/// <summary>
/// Валидатор запроса обновления токена (refresh передаётся из cookie).
/// </summary>
public sealed class RefreshTokenQueryValidator : AbstractValidator<RefreshTokenQuery>
{
    public RefreshTokenQueryValidator()
    {
        RuleFor(x => x.RefreshToken).NotEmpty().WithMessage("Refresh token обязателен (должен быть передан в cookie).");
    }
}
