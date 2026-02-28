using System.Collections.Concurrent;
using Microsoft.Extensions.Configuration;
using System.Reflection;

namespace WalletPlatform.Shared.Runtime.Features.AppFeatures.Base
{
    /// <summary>
    /// Фабрика функциональностей.
    /// </summary>
    public static class AppFeatureFactory
    {
        private const string FeaturesSectionName = "Features";
        private static readonly Type AppFeatureType = typeof(IAppFeature);

        private static readonly ConcurrentDictionary<Assembly, Type[]> FeatureTypesByAssembly = new();

        /// <summary>
        /// Возвращает список функциональностей.
        /// </summary>
        /// <param name="configuration">Настройки.</param>
        /// <param name="featureAssemblies">Сборки, где находятся функциональности.</param>
        /// <returns>Список функциональностей.</returns>
        public static IReadOnlyCollection<IAppFeature> GetAppFeatures(IConfiguration configuration, Assembly[] featureAssemblies)
        {
            var featuresSection = configuration.GetSection(FeaturesSectionName);
            if (!featuresSection.Exists())
            {
                return [];
            }

            var features = new List<IAppFeature>();
            var featuresOptions = new AppFeaturesOptions();

            configuration.Bind(featuresOptions);

            var assemblyFeatures = GetOrResolveFeatureTypes(featureAssemblies);

            foreach (var (featureName, featureOptions) in featuresOptions.Features)
            {
                if (featureOptions.Disabled)
                {
                    continue;
                }

                var featureType = Array.Find(assemblyFeatures, t => t.Name == $"{featureName}Feature");
                if (featureType == null)
                {
                    continue;
                }

                var feature = Activator.CreateInstance(featureType) as IAppFeature;
                feature!.Init(new AppFeatureInitRequest
                {
                    Name = featureName,
                    Order = featureOptions.Order,
                    Configuration = configuration,
                    OptionSection = configuration.GetSection(FeaturesSectionName).GetSection(featureName),
                    AdditionalAssemblies = featureAssemblies
                });
                features.Add(feature);
            }

            return features;
        }

        private static Type[] GetOrResolveFeatureTypes(Assembly[] featureAssemblies)
        {
            var list = new List<Type>();
            foreach (var asm in featureAssemblies)
            {
                var types = FeatureTypesByAssembly.GetOrAdd(asm, ResolveFeatureTypesFromAssembly);
                list.AddRange(types);
            }
            return list.ToArray();
        }

        private static Type[] ResolveFeatureTypesFromAssembly(Assembly assembly)
        {
            var loadable = GetLoadableTypes(assembly);
            return loadable
                .Where(t => !t.IsAbstract && !t.IsInterface && AppFeatureType.IsAssignableFrom(t))
                .ToArray();
        }

        /// <summary>
        /// Возвращает типы из сборки; при ReflectionTypeLoadException — только успешно загруженные.
        /// </summary>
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
    }
}
