using MediatR;

namespace WalletPlatform.Shared.Handlers.Queries;

/// <summary>
/// Запрос с результатом (MediatR IRequest&lt;TResult&gt;).
/// </summary>
/// <typeparam name="TResult">Тип результата.</typeparam>
public interface IQuery<TResult> : IRequest<TResult>
{
}

