namespace WalletPlatform.Shared.Runtime.Api.Features.AppFeatures.Authorization.Instances.SecurityService.Models
{
    /// <summary>
    /// Результат проверки сети на доверие.
    /// </summary>
    /// <param name="errors">Список ошибок.</param>
    public class SecurityServiceTokenValidationResult(IReadOnlyCollection<string> errors)
    {
        /// <summary>
        /// Идентификатор пользователя.
        /// </summary>
        public Guid UserId { get; private set; }

        /// <summary>
        /// Идентификатор сессии.
        /// </summary>
        public Guid Session { get; private set; }

        /// <summary>
        /// Возвращает успешный результат проверки.
        /// </summary>
        /// <returns>Успешный результат проверки.</returns>
        public static SecurityServiceTokenValidationResult Success(Guid userId, Guid session)
        {
            return new SecurityServiceTokenValidationResult(Array.Empty<string>().AsReadOnly())
            {
                UserId = userId,
                Session = session
            };
        }

        /// <summary>
        /// Возвращает результат проверки с ошибками.
        /// </summary>
        /// <param name="errors">Список ошибок.</param>
        /// <returns>Результат проверки с ошибками.</returns>
        public static SecurityServiceTokenValidationResult Error(IReadOnlyCollection<string> errors)
        {
            return new SecurityServiceTokenValidationResult(errors);
        }

        /// <summary>
        /// Список ошибок.
        /// </summary>
        public readonly IReadOnlyCollection<string> Errors = errors ?? [];

        /// <summary>
        /// Возвращает true, если нет ошибок.
        /// </summary>
        /// <param name="result">true, если нет ошибок.</param>
        public static implicit operator bool(SecurityServiceTokenValidationResult result)
        {
            return result.Errors == null || result.Errors.Count == 0;
        }
    }
}