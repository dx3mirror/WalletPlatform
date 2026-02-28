using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using System.IdentityModel.Tokens.Jwt;

namespace WalletPlatform.Shared.Runtime.Api.Helpers
{
    /// <summary>
    /// Helper для работы с токенами.
    /// </summary>
    internal static class ClaimHelper
    {
        /// <summary>
        /// Возвращает токен из заголовка.
        /// </summary>
        /// <param name="headers">Заголовки.</param>
        /// <returns>Токен.</returns>
        public static JwtSecurityToken? GetToken(IHeaderDictionary headers)
        {
            var token = headers.Authorization.FirstOrDefault()?.Replace($"{JwtBearerDefaults.AuthenticationScheme} ", string.Empty);
            if (string.IsNullOrEmpty(token))
            {
                return null;
            }

            var handler = new JwtSecurityTokenHandler();
            if (!handler.CanReadToken(token))
            {
                return null;
            }

            var jwtToken = handler.ReadJwtToken(token);
            return jwtToken;
        }

        /// <summary>
        /// Возвращает идентификатор пользователя из токена.
        /// </summary>
        /// <param name="jwtToken">Токен.</param>
        /// <returns>Идентификатор пользователя.</returns>
        internal static Guid? GetUserId(JwtSecurityToken? jwtToken)
        {
            if (jwtToken == null)
            {
                return null;
            }

            var userIdClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames.Sub)?.Value;

            return Guid.TryParse(userIdClaim, out var userId) ? userId : null;
        }
    }
}
