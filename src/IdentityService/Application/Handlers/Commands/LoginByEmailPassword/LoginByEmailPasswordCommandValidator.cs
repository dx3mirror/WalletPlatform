using FluentValidation;

namespace WalletPlatform.IdentityService.Application.Handlers.Commands.LoginByEmailPassword;

/// <summary>
/// Валидатор команды входа по email и паролю.
/// </summary>
public sealed class LoginByEmailPasswordCommandValidator : AbstractValidator<LoginByEmailPasswordCommand>
{
    public LoginByEmailPasswordCommandValidator()
    {
        RuleFor(c => c.Email)
            .NotEmpty().WithMessage("Email обязателен.")
            .EmailAddress().WithMessage("Некорректный формат email.");

        RuleFor(c => c.Password)
            .NotEmpty().WithMessage("Пароль обязателен.");
    }
}
