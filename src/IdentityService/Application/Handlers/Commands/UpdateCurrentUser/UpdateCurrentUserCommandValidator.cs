using FluentValidation;

namespace WalletPlatform.IdentityService.Application.Handlers.Commands.UpdateCurrentUser;

/// <summary>
/// Валидатор команды обновления данных текущего пользователя.
/// </summary>
public sealed class UpdateCurrentUserCommandValidator : AbstractValidator<UpdateCurrentUserCommand>
{
    public UpdateCurrentUserCommandValidator()
    {
        RuleFor(c => c.Request)
            .NotNull()
            .WithMessage("Тело запроса обязательно.");

        RuleFor(c => c.Request!.FirstName)
            .NotEmpty()
            .WithMessage("Имя обязательно.")
            .When(c => c.Request is not null);

        RuleFor(c => c.Request!.LastName)
            .NotEmpty()
            .WithMessage("Фамилия обязательна.")
            .When(c => c.Request is not null);
    }
}
