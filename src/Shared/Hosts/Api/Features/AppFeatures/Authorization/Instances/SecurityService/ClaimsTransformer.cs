using WalletPlatform.Shared.Contracts.Clients.Options;
using WalletPlatform.Shared.Contracts.Contracts.Access.Enums;
using WalletPlatform.Shared.Contracts.Exceptions.Abstract;
using WalletPlatform.Shared.Contracts.Options;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Json.Serialization;
using System.Text.Json;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Caching.Distributed;

namespace WalletPlatform.Shared.Runtime.Api.Features.AppFeatures.Authorization.Instances.SecurityService
{
    /// <summary>
    /// Трансформер claim'ов.
    /// </summary>
    public class ClaimsTransformer : IClaimsTransformation
    {
        private readonly IServiceProvider _provider;
        private readonly SecurityServiceOptions _options;
        private static readonly string UserRolesCacheKey = "UserRoles_{0}";

        /// <summary>
        /// Создаёт экземпляр <see cref="ClaimsTransformer"/>
        /// </summary>
        /// <param name="provider">Провайдер сервисов.</param>
        /// <param name="options">Настройки сервиса безопасности.</param>
        public ClaimsTransformer(IServiceProvider provider, IOptionsMonitor<SecurityServiceOptions> options)
        {
            _provider = provider;
            _options = options.CurrentValue;
        }

        /// <summary>
        /// Изменяет claim'ы
        /// </summary>
        /// <param name="principal">Principal.</param>
        /// <returns>Principal</returns>
        public async Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
        {
            var claimsIdentity = principal.Identity as ClaimsIdentity;
            if (claimsIdentity?.IsAuthenticated != true)
            {
                return principal;
            }

            var sub = principal.FindFirst(Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames.Sub);
            if (!Guid.TryParse(sub?.Value, out var userId))
            {
                return principal;
            }

            using var cancelTokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(10));
            CancellationToken cancellationToken = cancelTokenSource.Token;
            var roles = await GetUserRolesAsync(userId, cancellationToken);
            foreach (var role in roles)
            {
                claimsIdentity.AddClaim(new Claim(ClaimTypes.Role, role.ToString() ?? string.Empty));
            }

            return principal;
        }

        private async Task<IReadOnlyCollection<RoleTypes>> GetUserRolesAsync(Guid userId, CancellationToken cancellationToken)
        {
            var roles = await GetUserRolesFromCacheAsync(userId, cancellationToken);
            if (roles.Count != 0)
            {
                return roles;
            }

            var factory = _provider.GetRequiredService<IHttpClientFactory>();
            using var securityService = factory.CreateClient();

            var url = string.Format(_options.UserRoleEndpoint ?? "{0}", userId);
            var message = new HttpRequestMessage(HttpMethod.Get, url);
            var authorization = AuthenticationHeaderValue.Parse($"{TrustedNetworkOptions.Scheme} {TrustedNetworkOptions.System}");
            message.Headers.Authorization = authorization;

            var response = await securityService.SendAsync(message, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await response.Content.ReadAsStringAsync(cancellationToken);
                throw new ReadableException($"Произошла ошибка при запросе {url}. Ответ: {response.StatusCode}: {errorMessage}");
            }

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            roles = JsonSerializer.Deserialize<IReadOnlyCollection<RoleTypes>>(content, GetJsonSerializerOptions()) ?? [];

            await SaveUserRoleCacheAsync(userId, roles, cancellationToken);

            return roles;
        }

        private async Task SaveUserRoleCacheAsync(Guid userId, IReadOnlyCollection<RoleTypes> roles, CancellationToken cancellationToken)
        {
            if (roles.Count == 0)
            {
                return;
            }

            var cache = _provider.GetService<IDistributedCache>();
            if (cache == null)
            {
                return;
            }

            var json = JsonSerializer.Serialize(roles, GetJsonSerializerOptions());
            var options = new DistributedCacheEntryOptions() { AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1) };
            await cache.SetStringAsync(string.Format(UserRolesCacheKey, userId), json, options, cancellationToken);
        }

        private async Task<IReadOnlyCollection<RoleTypes>> GetUserRolesFromCacheAsync(Guid userId, CancellationToken cancellationToken)
        {
            var cache = _provider.GetService<IDistributedCache>();
            if (cache == null)
            {
                return [];
            }

            var json = await cache.GetStringAsync(string.Format(UserRolesCacheKey, userId), cancellationToken);
            if (string.IsNullOrEmpty(json))
            {
                return [];
            }
            return JsonSerializer.Deserialize<IReadOnlyCollection<RoleTypes>>(json, GetJsonSerializerOptions()) ?? [];
        }

        private static JsonSerializerOptions GetJsonSerializerOptions()
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };
            options.Converters.Add(new JsonStringEnumConverter());
            return options;
        }
    }
}
