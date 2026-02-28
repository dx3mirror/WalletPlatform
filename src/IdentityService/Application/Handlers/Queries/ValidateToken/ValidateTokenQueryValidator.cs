using FluentValidation;

namespace WalletPlatform.IdentityService.Application.Handlers.Queries.ValidateToken;

/// <summary>
/// Валидатор запроса валидации токена.
/// </summary>
public sealed class ValidateTokenQueryValidator : AbstractValidator<ValidateTokenQuery>
{
    public ValidateTokenQueryValidator()
    {
        RuleFor(q => q.Token)
            .NotEmpty().WithMessage("Токен обязателен.");
    }
}
