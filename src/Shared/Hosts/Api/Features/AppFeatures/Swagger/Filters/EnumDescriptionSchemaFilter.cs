using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.ComponentModel;
using System.Reflection;

namespace WalletPlatform.Shared.Runtime.Api.Features.AppFeatures.Swagger.Filters
{
    /// <summary>
    /// Добавляет описание значений enum из DescriptionAttribute и XML-комментариев.
    /// </summary>
    public class EnumDescriptionSchemaFilter : ISchemaFilter
    {
        /// <summary>
        /// Применяет фильтр
        /// </summary>
        /// <param name="schema">Схема</param>
        /// <param name="context">Контекст фильтра</param>
        public void Apply(OpenApiSchema schema, SchemaFilterContext context)
        {
            var type = context.Type;
            if (!type.IsEnum)
            {
                return;
            }

            var fields = type.GetFields(BindingFlags.Public | BindingFlags.Static);
            var descriptions = fields
                .Select(f =>
                {
                    var value = Convert.ToInt32(f.GetValue(null));
                    var name = f.Name;
                    var desc = f.GetCustomAttribute<DescriptionAttribute>()?.Description
                               ?? f.GetCustomAttribute<System.Xml.Serialization.XmlEnumAttribute>()?.Name
                               ?? string.Empty;
                    return $"{name} ({value}); {desc}";
                });

            schema.Description += $"\n\nВозможные значения:\n• {string.Join("\n• ", descriptions)}";
        }
    }
}
