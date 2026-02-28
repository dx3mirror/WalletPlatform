using MediatR;

namespace WalletPlatform.Shared.Handlers.Behaviors.AccessValidator;

/// <summary>
/// Обработчик валидации доступа к запросу.
/// </summary>
/// <typeparam name="TRequest">Тип запроса.</typeparam>
public interface IAccessValidatorHandler<in TRequest>
    where TRequest : IBaseRequest
{
    /// <summary>
    /// Проверяет доступ. При отказе — бросает исключение.
    /// </summary>
    Task ValidateAsync(TRequest request, CancellationToken cancellationToken);
}
