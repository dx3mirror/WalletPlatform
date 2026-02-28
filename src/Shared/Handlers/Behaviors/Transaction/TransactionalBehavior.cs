using MediatR;
using WalletPlatform.Shared.Handlers.Commands;
using WalletPlatform.Shared.Handlers.Internal;
using WalletPlatform.Shared.Infrastructures.Postgres.Session;

namespace WalletPlatform.Shared.Handlers.Behaviors.Transaction;

/// <summary>
/// Pipeline: для команд открывает сессию/транзакцию, после handler — commit или rollback.
/// Использует IDataSessionFactory из Infrastructure.
/// </summary>
public class TransactionalBehavior<TRequest, TResult>(IDataSessionFactory dataSessionFactory)
    : IPipelineBehavior<TRequest, TResult>
    where TRequest : notnull, IRequest<TResult>
{
    public async Task<TResult> Handle(TRequest request, RequestHandlerDelegate<TResult> next, CancellationToken cancellationToken)
    {
        if (!RequestTypeCache.IsCommand(request.GetType()))
        {
            return await next();
        }

        await using var session = dataSessionFactory.Create();
        var isExternal = session.HasActiveTransaction;

        try
        {
            if (!isExternal)
            {
                await session.BeginTransactionAsync(cancellationToken);
            }

            var result = await next();

            await session.CommitAsync(cancellationToken);
            return result;
        }
        catch (Exception ex)
        {
            if (ex is IIgnoreRollbackException)
            {
                await session.CommitAsync(cancellationToken);
                throw ex.InnerException ?? ex;
            }

            if (!isExternal)
            {
                try
                {
                    await session.RollbackAsync(cancellationToken);
                }
                catch (Exception inner)
                {
                    throw new AggregateException(inner, ex);
                }
            }

            throw;
        }
    }
}
