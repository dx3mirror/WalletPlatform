using FluentValidation;

namespace WalletPlatform.IdentityService.Application.Handlers.Commands.RegisterByEmailPassword;

/// <summary>
/// Валидатор команды регистрации по email и паролю.
/// </summary>
public sealed class RegisterByEmailPasswordCommandValidator : AbstractValidator<RegisterByEmailPasswordCommand>
{
    private const int PasswordMinLength = 8;

    public RegisterByEmailPasswordCommandValidator()
    {
        RuleFor(c => c.Email)
            .NotEmpty().WithMessage("Email обязателен.")
            .EmailAddress().WithMessage("Некорректный формат email.");

        RuleFor(c => c.Password)
            .NotEmpty().WithMessage("Пароль обязателен.")
            .MinimumLength(PasswordMinLength)
            .WithMessage($"Пароль должен быть не короче {PasswordMinLength} символов.");

        RuleFor(c => c.FirstName)
            .NotEmpty().WithMessage("Имя обязательно.");

        RuleFor(c => c.LastName)
            .NotEmpty().WithMessage("Фамилия обязательна.");
    }
}
