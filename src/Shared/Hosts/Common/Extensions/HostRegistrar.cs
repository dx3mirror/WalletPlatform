using System.Collections.Concurrent;
using System.Reflection;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using WalletPlatform.Shared.Runtime.Features.AppFeatures.Base;
using WalletPlatform.Shared.Runtime.Runtime;

namespace WalletPlatform.Shared.Runtime.Extensions
{
    /// <summary>
    /// Регистрация для хостов.
    /// </summary>
    public static class HostRegistrar
    {
        private const string FeaturesSectionName = "Features";
        private static readonly ConcurrentDictionary<Assembly, Type[]> FeatureTypesByAssembly = new();

        /// <summary>
        /// Использование локализации.
        /// </summary>
        /// <param name="builder">Builder приложения</param>
        /// <returns>Builder приложения</returns>
        public static IApplicationBuilder UseLocalization(this IApplicationBuilder builder)
        {
            builder.UseRequestLocalization("ru-RU");

            return builder;
        }

        /// <summary>
        /// Регистрация функциональностей.
        /// </summary>
        /// <param name="services">Коллекция сервисов.</param>
        /// <param name="loggingBuilder">Builder логирования.</param>
        /// <param name="hostBuilder">Builder хоста.</param>
        /// <param name="configuration">Конфигурация.</param>
        /// <param name="featureAssemblies">Сборки, где находятся функциональности.</param>
        /// <returns>Коллекция сервисов.</returns>
        public static IServiceCollection AddRuntimeSteps(
            this IServiceCollection services,
            IHostBuilder hostBuilder,
            ILoggingBuilder loggingBuilder,
            IConfiguration configuration,
            Assembly[] featureAssemblies)
        {
            IReadOnlyCollection<IHostStep> steps = CreateSteps(configuration, featureAssemblies);
            foreach (var step in steps.OrderBy(x => x.Order))
            {
                step.ConfigureServices(services, hostBuilder, loggingBuilder);
                services.AddSingleton(step);
            }

            return services;
        }

        /// <summary>
        /// Регистрация функциональностей (перегрузка для IHostApplicationBuilder).
        /// </summary>
        public static IServiceCollection AddRuntimeSteps(
            this IServiceCollection services,
            IHostApplicationBuilder hostBuilder,
            ILoggingBuilder loggingBuilder,
            IConfiguration configuration,
            Assembly[] featureAssemblies)
        {
            IReadOnlyCollection<IHostStep> steps = CreateSteps(configuration, featureAssemblies);
            foreach (var step in steps.OrderBy(x => x.Order))
            {
                step.ConfigureServices(services, hostBuilder, loggingBuilder);
                services.AddSingleton(step);
            }

            return services;
        }

        /// <summary>
        /// Выполняет внедрение фич в пайплайн вызова.
        /// </summary>
        public static IApplicationBuilder UseRuntimeSteps(this IApplicationBuilder app, IWebHostEnvironment environment)
        {
            var ordered = app.ApplicationServices.GetServices<IHostStep>().OrderBy(x => x.Order).ToList();

            foreach (var step in ordered)
            {
                try
                {
                    step.ConfigureApp(app, environment);
                }
                catch (System.Reflection.TargetInvocationException tex)
                {
                    var featureName = step.GetType().FullName ?? step.GetType().Name;
                    var inner = tex.InnerException;
                    throw new InvalidOperationException(
                        $"Шаг '{featureName}' выбросил исключение при вызове ConfigureApp.",
                        inner ?? tex);
                }
            }

            app.UseEndpoints(eb =>
            {
                foreach (var step in ordered)
                {
                    try
                    {
                        step.MapEndpoints(eb);
                    }
                    catch (System.Reflection.TargetInvocationException tex)
                    {
                        var featureName = step.GetType().FullName ?? step.GetType().Name;
                        throw new InvalidOperationException(
                            $"Шаг '{featureName}' выбросил исключение при вызове MapEndpoints.",
                            tex.InnerException ?? tex);
                    }
                }
            });

            return app;
        }

        [Obsolete("Use AddRuntimeSteps")]
        public static IServiceCollection AddFeatures(
            this IServiceCollection services,
            IHostBuilder hostBuilder,
            ILoggingBuilder loggingBuilder,
            IConfiguration configuration,
            Assembly[] featureAssemblies)
            => AddRuntimeSteps(services, hostBuilder, loggingBuilder, configuration, featureAssemblies);

        [Obsolete("Use AddRuntimeSteps")]
        public static IServiceCollection AddFeatures(
            this IServiceCollection services,
            IHostApplicationBuilder hostBuilder,
            ILoggingBuilder loggingBuilder,
            IConfiguration configuration,
            Assembly[] featureAssemblies)
            => AddRuntimeSteps(services, hostBuilder, loggingBuilder, configuration, featureAssemblies);

        [Obsolete("Use UseRuntimeSteps")]
        public static IApplicationBuilder UseFeatures(this IApplicationBuilder app, IWebHostEnvironment environment)
            => UseRuntimeSteps(app, environment);

        private static IReadOnlyCollection<IHostStep> CreateSteps(IConfiguration configuration, Assembly[] featureAssemblies)
        {
            var featureTypes = GetOrResolveFeatureTypes(featureAssemblies);
            var features = new List<IHostStep>(featureTypes.Length);

            foreach (Type featureType in featureTypes)
            {
                string featureName = GetFeatureName(featureType);
                IConfigurationSection optionSection = configuration.GetSection(FeaturesSectionName).GetSection(featureName);
                if (!optionSection.Exists())
                {
                    continue;
                }

                AppFeatureOptions featureOptions = optionSection.Get<AppFeatureOptions>() ?? new AppFeatureOptions();
                if (featureOptions.Disabled)
                {
                    continue;
                }

                if (Activator.CreateInstance(featureType) is not IAppFeature feature)
                {
                    continue;
                }

                feature.Init(new AppFeatureInitRequest
                {
                    Name = featureName,
                    Order = featureOptions.Order,
                    Configuration = configuration,
                    OptionSection = optionSection,
                    AdditionalAssemblies = featureAssemblies
                });

                features.Add(new AppFeatureHostStep(feature));
            }

            return features;
        }

        private static Type[] GetOrResolveFeatureTypes(Assembly[] featureAssemblies)
        {
            var list = new List<Type>();
            foreach (var asm in featureAssemblies)
            {
                Type[] types = FeatureTypesByAssembly.GetOrAdd(asm, ResolveFeatureTypesFromAssembly);
                list.AddRange(types);
            }

            return list.DistinctBy(x => x.FullName).ToArray();
        }

        private static Type[] ResolveFeatureTypesFromAssembly(Assembly assembly)
        {
            Type[] loadable = GetLoadableTypes(assembly);
            return loadable
                .Where(t => !t.IsAbstract && !t.IsInterface && typeof(IAppFeature).IsAssignableFrom(t))
                .ToArray();
        }

        private static Type[] GetLoadableTypes(Assembly assembly)
        {
            try
            {
                return assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException ex)
            {
                return ex.Types.Where(static t => t != null).ToArray()!;
            }
        }

        private static string GetFeatureName(Type featureType)
        {
            const string suffix = "Feature";
            string name = featureType.Name;
            return name.EndsWith(suffix, StringComparison.Ordinal) ? name[..^suffix.Length] : name;
        }
    }
}
