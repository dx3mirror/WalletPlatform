using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.JsonWebTokens;
using System.Security.Claims;
using WalletPlatform.Shared.Contracts.Clients.Keycloak;

namespace WalletPlatform.Shared.Runtime.Api.Features.AppFeatures.Authorization.Instances.Keycloak;

/// <summary>
/// Трансформер claim'ов: добавляет роли из JWT (realm_access) и при необходимости из Keycloak API.
/// </summary>
public class ClaimsTransformer : IClaimsTransformation
{
    private const string RealmAccessClaimType = "realm_access";

    /// <summary>Форма claim realm_access в JWT Keycloak: {"roles": ["manager", ...]}.</summary>
    private sealed class RealmAccessDto
    {
        [System.Text.Json.Serialization.JsonPropertyName("roles")]
        public List<string>? Roles { get; set; }
    }

    private readonly IServiceProvider _provider;

    public ClaimsTransformer(IServiceProvider provider)
    {
        _provider = provider;
    }

    /// <inheritdoc />
    public async Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        var claimsIdentity = principal.Identity as ClaimsIdentity;
        if (claimsIdentity?.IsAuthenticated != true)
        {
            return principal;
        }

        AddRealmRolesFromToken(claimsIdentity, principal);

        var sub = principal.FindFirst(JwtRegisteredClaimNames.Sub);
        if (!Guid.TryParse(sub?.Value, out var userId))
        {
            return principal;
        }

        var keycloakUserApiClient = _provider.GetRequiredService<IKeycloakUserApiExternalClient>();
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        var roles = await keycloakUserApiClient.GetCachedUserRolesAsync(userId, cts.Token);
        foreach (var role in roles)
        {
            if (!claimsIdentity.HasClaim(ClaimTypes.Role, role.ToString()))
            {
                claimsIdentity.AddClaim(new Claim(ClaimTypes.Role, role.ToString()));
            }
        }

        return principal;
    }

    /// <summary>
    /// Извлекает realm-роли из claim "realm_access" в JWT (формат Keycloak: {"roles": ["manager", ...]}) и добавляет их как ClaimTypes.Role.
    /// </summary>
    private static void AddRealmRolesFromToken(ClaimsIdentity claimsIdentity, ClaimsPrincipal principal)
    {
        var realmAccessClaim = principal.FindFirst(RealmAccessClaimType);
        if (realmAccessClaim?.Value == null)
        {
            return;
        }

        try
        {
            var dto = JsonSerializer.Deserialize<RealmAccessDto>(realmAccessClaim.Value);
            if (dto?.Roles == null)
            {
                return;
            }

            foreach (var roleName in dto.Roles)
            {
                if (string.IsNullOrEmpty(roleName))
                {
                    continue;
                }

                if (!claimsIdentity.HasClaim(ClaimTypes.Role, roleName))
                {
                    claimsIdentity.AddClaim(new Claim(ClaimTypes.Role, roleName));
                }
            }
        }
        catch (JsonException)
        {
            // невалидный JSON — пропускаем
        }
    }
}
