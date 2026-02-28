using WalletPlatform.Shared.Contracts.Clients.Options;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Encodings.Web;
using WalletPlatform.Shared.Contracts.Exceptions.Authorization;

namespace WalletPlatform.Shared.Runtime.Api.Features.AppFeatures.Authorization.Instances.SecurityService
{
    /// <summary>
    /// Обработчик валидации доверенных сетей.
    /// </summary>
    public class SecurityServiceTokenAuthorizationHandler : AuthenticationHandler<SecurityServiceOptions>
    {
        private readonly ISecurityServiceTokenValidator _validator;

        /// <summary>
        /// Инициализирует экземпляр <see cref="SecurityServiceTokenAuthorizationHandler"/>.
        /// </summary>
        public SecurityServiceTokenAuthorizationHandler(
            IOptionsMonitor<SecurityServiceOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder,
            ISecurityServiceTokenValidator validator)
            : base(options, logger, encoder)
        {
            _validator = validator;
        }

        /// <inheritdoc />
        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var identity = Context.User.Identity;
            _ = identity ?? throw new AuthorizationException(nameof(identity));

            var schemeName = JwtBearerDefaults.AuthenticationScheme;

            if (identity.IsAuthenticated
                && identity.AuthenticationType != null
                && identity.AuthenticationType.Equals(schemeName, StringComparison.OrdinalIgnoreCase))
            {
                return AuthenticateResult.Success(new AuthenticationTicket(Context.User, schemeName));
            }

            var isExistAuthenticateHeader = TryGetRoleFromAuthenticateHeader(schemeName, out _, out var failResult);
            if (!isExistAuthenticateHeader)
            {
                return await failResult!;
            }

            using var cancelTokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            CancellationToken cancellationToken = cancelTokenSource.Token;
            var result = await _validator.ValidateAsync(Request, cancellationToken);
            if (!result)
            {
                Logger.LogError("Попытка аутентификации отклонена. {Errors}", string.Join(Environment.NewLine, result.Errors));
                return AuthenticateResult.Fail("Аутентификация отклонена. Сеть не входит в перечень доверенных.");
            }

            var principal = new ClaimsPrincipal(CreateIdentity(schemeName, result.UserId, result.Session));
            var trustedTicker = new AuthenticationTicket(principal, schemeName);

            return AuthenticateResult.Success(trustedTicker);
        }

        private bool TryGetRoleFromAuthenticateHeader(string schemeName, out string role, out Task<AuthenticateResult>? fromResult)
        {
            role = "";
            fromResult = null;

            if (!Request.Headers.TryGetValue(HeaderNames.Authorization, out var authorization) &&
                !Request.Headers.TryGetValue("AuthorizationHeader", out authorization))
            {
                fromResult = Task.FromResult(AuthenticateResult.Fail($"Не задан заголовок '{HeaderNames.Authorization}'"));
                return false;
            }

            var authorizationParts = authorization
                                        .ToString()
                                        .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                                        .Select(p => p.Trim());

            var scheme = authorizationParts.ElementAtOrDefault(index: 0);
            if (!schemeName.Equals(scheme, StringComparison.OrdinalIgnoreCase))
            {
                fromResult = Task.FromResult(AuthenticateResult.Fail("Задана неподдерживаемая схема аутентификации"));
                return false;
            }

            role = authorizationParts.ElementAtOrDefault(index: 1) ?? string.Empty;
            if (string.IsNullOrEmpty(role))
            {
                fromResult =
                    Task.FromResult(AuthenticateResult.Fail("Не задана роль пользователя, запросившего аутентификацию"));
                return false;
            }

            return true;
        }

        private static ClaimsIdentity CreateIdentity(string scheme, Guid userId, Guid session)
        {
            var claims = new List<Claim>
                {
                    new (Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames.Sub, userId.ToString()),
                    new (Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames.Sid, session.ToString())
                };

            return new ClaimsIdentity(claims, scheme);
        }
    }
}
