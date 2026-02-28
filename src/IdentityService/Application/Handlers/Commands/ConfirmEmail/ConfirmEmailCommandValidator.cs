using FluentValidation;

namespace WalletPlatform.IdentityService.Application.Handlers.Commands.ConfirmEmail;

/// <summary>
/// Валидатор команды подтверждения email.
/// </summary>
public sealed class ConfirmEmailCommandValidator : AbstractValidator<ConfirmEmailCommand>
{
    public ConfirmEmailCommandValidator()
    {
        RuleFor(c => c.Email)
            .NotEmpty().WithMessage("Email обязателен.")
            .EmailAddress().WithMessage("Некорректный формат email.");

        RuleFor(c => c.Code)
            .NotEmpty().WithMessage("Код подтверждения обязателен.");
    }
}
