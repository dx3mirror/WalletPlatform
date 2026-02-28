using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace WalletPlatform.Shared.Runtime.Features.AppFeatures.Swagger.Filters
{
    /// <summary>
    /// Фильтр который убирает параметр версии api.
    /// </summary>
    public class ApiVersionFilter: IOperationFilter
    {
        /// <inheritdoc/>
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var parametersToRemove = operation.Parameters.Where(x => x.Name == "api-version").ToList();
            foreach (var parameter in parametersToRemove)
                operation.Parameters.Remove(parameter);
        }
    }
}
