using MediatR;

namespace WalletPlatform.Shared.Handlers.Commands;

/// <summary>
/// Маркер команды без возврата результата (MediatR IRequest).
/// </summary>
public interface ICommand : IRequest
{
}

/// <summary>
/// Команда с результатом (MediatR IRequest&lt;TResult&gt;).
/// </summary>
/// <typeparam name="TResult">Тип результата.</typeparam>
public interface ICommand<TResult> : IRequest<TResult>
{
}

