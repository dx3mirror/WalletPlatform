using System.Reflection;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using WalletPlatform.Shared.Handlers.Commands;
using WalletPlatform.Shared.Handlers.Events;
using WalletPlatform.Shared.Handlers.Queries;

namespace WalletPlatform.Shared.Handlers.Extensions;

/// <summary>
/// Регистрация в DI: FluentValidation-валидаторы, MediatR request/notification handlers из сборки.
/// </summary>
public static class HandlersRegistrar
{
    private static readonly Type[] RequestHandlerInterfaces =
    [
        typeof(IQueryHandler<,>),
        typeof(ICommandHandler<,>),
        typeof(ICommandHandler<>)
    ];

    public static IServiceCollection AddAssemblyHandlers(this IServiceCollection services, Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(assembly);

        return services
            .AddValidators(assembly)
            .AddRequestHandlers(assembly)
            .AddEventHandlers(assembly);
    }

    /// <summary>
    /// Регистрирует FluentValidation-валидаторы из сборки (Transient).
    /// </summary>
    public static IServiceCollection AddValidators(this IServiceCollection services, Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(assembly);

        services.AddValidatorsFromAssembly(assembly, ServiceLifetime.Transient);
        return services;
    }

    /// <summary>
    /// Регистрирует IRequestHandler из сборки по контрактам ICommandHandler / IQueryHandler (Scoped).
    /// </summary>
    public static IServiceCollection AddRequestHandlers(this IServiceCollection services, Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(assembly);

        foreach (var type in assembly.DefinedTypes)
        {
            if (type.IsAbstract || type.IsInterface || type.IsGenericTypeDefinition)
            {
                continue;
            }

            foreach (var iface in type.GetInterfaces())
            {
                if (!iface.IsGenericType)
                {
                    continue;
                }

                var def = iface.GetGenericTypeDefinition();
                if (def != typeof(IRequestHandler<,>) && def != typeof(IRequestHandler<>))
                {
                    continue;
                }

                if (!ImplementsOurHandlerContract(type, iface))
                {
                    continue;
                }

                services.TryAddScoped(iface, type);
            }
        }

        return services;
    }

    /// <summary>
    /// Регистрирует INotificationHandler для типов, реализующих IEventHandler&lt;T&gt;, из сборки (Scoped).
    /// </summary>
    public static IServiceCollection AddEventHandlers(this IServiceCollection services, Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(assembly);

        foreach (var type in assembly.DefinedTypes)
        {
            if (type.IsAbstract || type.IsInterface)
            {
                continue;
            }

            if (!ImplementsEventHandler(type))
            {
                continue;
            }

            foreach (var iface in type.GetInterfaces())
            {
                if (iface.IsGenericType && iface.GetGenericTypeDefinition() == typeof(INotificationHandler<>))
                {
                    services.TryAddScoped(iface, type);
                    break;
                }
            }
        }

        return services;
    }

    private static bool ImplementsEventHandler(Type type)
    {
        foreach (var i in type.GetInterfaces())
        {
            if (i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEventHandler<>))
            {
                return true;
            }
        }
        return false;
    }

    private static bool ImplementsOurHandlerContract(Type handlerType, Type mediatRInterface)
    {
        foreach (var i in handlerType.GetInterfaces())
        {
            if (!i.IsGenericType)
            {
                continue;
            }
            if (Array.IndexOf(RequestHandlerInterfaces, i.GetGenericTypeDefinition()) >= 0)
            {
                return true;
            }
        }
        return false;
    }
}
