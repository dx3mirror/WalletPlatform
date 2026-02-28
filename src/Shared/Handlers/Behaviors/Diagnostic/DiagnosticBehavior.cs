using System.Diagnostics;
using MediatR;

namespace WalletPlatform.Shared.Handlers.Behaviors.Diagnostic;

/// <summary>
/// Поведение диагностики запросов: вызывает зарегистрированные IDiagnosticHandler (PreHandle/PostHandle), ведёт Activity, при исключении записывает его в Activity.
/// </summary>
public class DiagnosticBehavior<TRequest, TResponse>(
    IEnumerable<IDiagnosticHandler<TRequest, TResponse>> handlersWithResult,
    IEnumerable<IDiagnosticHandler<TRequest>> handlersWithoutResult)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull, IRequest<TResponse>
{
    /// <inheritdoc />
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        TResponse response;
        var activities = new List<Activity?>();

        try
        {
            PreHandle(request, activities);
            response = await next();
            PostHandle(request, response, activities);
        }
        catch (Exception ex)
        {
            foreach (var activity in activities)
            {
                activity?.AddException(ex);
                activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
            }
            throw;
        }
        finally
        {
            foreach (var activity in activities)
            {
                activity?.Dispose();
            }
        }

        return response;
    }

    private void PreHandle(TRequest request, List<Activity?> activities)
    {
        foreach (var handler in handlersWithResult)
        {
            activities.Add(handler.PreHandle(request));
        }
        foreach (var handler in handlersWithoutResult)
        {
            activities.Add(handler.PreHandle(request));
        }
    }

    private void PostHandle(TRequest request, TResponse response, List<Activity?> activities)
    {
        var index = 0;
        foreach (var handler in handlersWithResult)
        {
            handler.PostHandle(activities[index], request, response);
            index++;
        }
        foreach (var handler in handlersWithoutResult)
        {
            handler.PostHandle(activities[index], request);
            index++;
        }
    }
}
