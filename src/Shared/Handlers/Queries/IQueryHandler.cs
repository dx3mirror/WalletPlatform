using MediatR;

namespace WalletPlatform.Shared.Handlers.Queries;

/// <summary>
/// Обработчик запроса (MediatR IRequestHandler).
/// </summary>
/// <typeparam name="TQuery">Тип запроса.</typeparam>
/// <typeparam name="TResult">Тип результата.</typeparam>
public interface IQueryHandler<in TQuery, TResult> : IRequestHandler<TQuery, TResult>
    where TQuery : IQuery<TResult>
{
}

