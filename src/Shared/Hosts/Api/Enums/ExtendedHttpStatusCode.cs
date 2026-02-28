namespace WalletPlatform.Shared.Runtime.Api.Enums
{
    /// <summary>
    /// Расширенные статусы http запроса
    /// </summary>
    public enum ExtendedHttpStatusCode
    {
        /// <summary>
        /// Запрос не может быть выполнен, поскольку клиент не предоставил достаточно информации
        /// </summary>
        RetryWith = 449
    }
}