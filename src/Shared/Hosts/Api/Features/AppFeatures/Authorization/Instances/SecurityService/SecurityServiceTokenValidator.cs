using WalletPlatform.Shared.Contracts.Clients.Options;
using WalletPlatform.Shared.Contracts.Exceptions;
using WalletPlatform.Shared.Contracts.Options;
using WalletPlatform.Shared.Runtime.Api.Features.AppFeatures.Authorization.Instances.SecurityService.Models;
using WalletPlatform.Shared.Runtime.Api.Helpers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Polly;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;

namespace WalletPlatform.Shared.Runtime.Api.Features.AppFeatures.Authorization.Instances.SecurityService
{
    ///<inheritdoc/>
    public class SecurityServiceTokenValidator : ISecurityServiceTokenValidator
    {
        private readonly SecurityServiceOptions _options;
        private readonly IServiceProvider _provider;

        /// <summary>
        /// Конструктор.
        /// </summary>
        /// <param name="provider">Провайдер сервисов.</param>
        /// <param name="options">Настройки.</param>
        public SecurityServiceTokenValidator(IServiceProvider provider, IOptionsMonitor<SecurityServiceOptions> options)
        {
            _options = options.CurrentValue;
            _provider = provider;
        }

        /// <inheritdoc/>
        public async Task<SecurityServiceTokenValidationResult> ValidateAsync(HttpRequest request, CancellationToken cancellationToken)
        {
            JwtSecurityToken? jwtToken = ClaimHelper.GetToken(request.Headers);
            if (jwtToken == null)
            {
                return SecurityServiceTokenValidationResult.Error(["Не удалось получить токен."]);
            }

            var response = await ValidateTokenAsync(jwtToken.RawData, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                var errorMessage = await response.Content.ReadAsStringAsync(cancellationToken);
                return SecurityServiceTokenValidationResult.Error([errorMessage]);
            }

            // Пример получения конкретного значения
            var userId = jwtToken.Claims.FirstOrDefault(c => c.Type == Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames.Sub)?.Value
                            ?? throw new NotFoundException("Не найден идентификатор пользователя в токене.");
            // Пример получения конкретного значения
            var session = jwtToken.Claims.FirstOrDefault(c => c.Type == Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames.Sid)?.Value
                            ?? throw new NotFoundException("Не найден идентификатор сессии в токене.");
            return SecurityServiceTokenValidationResult.Success(Guid.Parse(userId), Guid.Parse(session));
        }

        private async Task<HttpResponseMessage> ValidateTokenAsync(string token, CancellationToken cancellationToken)
        {
            var factory = _provider.GetRequiredService<IHttpClientFactory>();
            using var securityService = factory.CreateClient();

            var url = $"{_options.ValidationEndpoint}?token={token}";
            var message = new HttpRequestMessage(HttpMethod.Get, url);
            var authorization = AuthenticationHeaderValue.Parse($"{TrustedNetworkOptions.Scheme} {TrustedNetworkOptions.System}");
            message.Headers.Authorization = authorization;

            var response = await securityService.SendAsync(message, cancellationToken);
            return response;
        }
    }

}
