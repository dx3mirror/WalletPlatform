using System.Reflection;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using WalletPlatform.Shared.Handlers.Behaviors.AccessValidator;
using WalletPlatform.Shared.Handlers.Behaviors.Caching;
using WalletPlatform.Shared.Handlers.Behaviors.DataValidator;
using WalletPlatform.Shared.Handlers.Behaviors.Diagnostic;
using WalletPlatform.Shared.Handlers.Behaviors.Events;
using WalletPlatform.Shared.Handlers.Behaviors.Logger;
using WalletPlatform.Shared.Handlers.Behaviors.Transaction;
using WalletPlatform.Shared.Infrastructures.Postgres.Session;

namespace WalletPlatform.Shared.Handlers.Extensions;

/// <summary>
/// Регистрация MediatR и pipeline: Caching → Diagnostic → AccessValidator → Validation → Logger → EventSending → Transaction (если есть IDataSessionFactory).
/// </summary>
public static class MediatrRegistrar
{
    /// <summary>
    /// Регистрирует MediatR из сборки и стандартные pipeline-поведения.
    /// Перед вызовом при необходимости зарегистрируйте IDataSessionFactory (тогда добавится TransactionalBehavior).
    /// Для кеширования запросов зарегистрируйте IDistributedCache (например, через RedisFeature).
    /// </summary>
    public static IServiceCollection AddMediatR(this IServiceCollection services, Assembly assembly)
    {
        services
            .AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly))
            .AddScoped<IEventMessageProvider, EventMessageProvider>()
            .AddTransient(typeof(IDiagnosticHandler<,>), typeof(DefaultDiagnosticHandler<,>))
            .AddTransient(typeof(IPipelineBehavior<,>), typeof(CachingBehavior<,>))
            .AddTransient(typeof(IPipelineBehavior<,>), typeof(DiagnosticBehavior<,>))
            .AddTransient(typeof(IPipelineBehavior<,>), typeof(AccessValidatorBehavior<,>))
            .AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationRequestBehavior<,>))
            .AddAccessValidatorHandlers(assembly)
            .AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggerBehavior<,>))
            .AddTransient(typeof(IPipelineBehavior<,>), typeof(EventSendingBehavior<,>));

        if (HasRegistration(services, typeof(IDataSessionFactory)))
        {
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(TransactionalBehavior<,>));
        }

        return services;
    }

    private static bool HasRegistration(IServiceCollection services, Type serviceType)
    {
        foreach (var d in services)
        {
            if (d.ServiceType == serviceType)
            {
                return true;
            }
        }
        return false;
    }

    private static IServiceCollection AddAccessValidatorHandlers(this IServiceCollection services, Assembly assembly)
    {
        var handlerType = typeof(IAccessValidatorHandler<>);
        foreach (var type in assembly.GetTypes())
        {
            if (type.IsAbstract || type.IsInterface)
            {
                continue;
            }

            foreach (var iface in type.GetInterfaces())
            {
                if (!iface.IsGenericType || iface.GetGenericTypeDefinition() != handlerType)
                {
                    continue;
                }

                services.AddTransient(iface, type);
                break;
            }
        }

        return services;
    }
}
