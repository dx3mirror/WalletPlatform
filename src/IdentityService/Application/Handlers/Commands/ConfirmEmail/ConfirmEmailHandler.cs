using WalletPlatform.IdentityService.Application.AppServices.Interfaces;
using WalletPlatform.Shared.Handlers.Commands;

namespace WalletPlatform.IdentityService.Application.Handlers.Commands.ConfirmEmail;

/// <summary>
/// Обработчик команды подтверждения email.
/// </summary>
public sealed class ConfirmEmailHandler : ICommandHandler<ConfirmEmailCommand>
{
    private readonly IIdentityAuthenticationService _authService;

    public ConfirmEmailHandler(IIdentityAuthenticationService authService)
    {
        _authService = authService;
    }

    /// <inheritdoc />
    public Task Handle(ConfirmEmailCommand request, CancellationToken cancellationToken)
        => _authService.ConfirmEmailAsync(request.Email, request.Code, cancellationToken);
}
