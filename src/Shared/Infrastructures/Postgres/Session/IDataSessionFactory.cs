namespace WalletPlatform.Shared.Infrastructures.Postgres.Session;

/// <summary>
/// Фабрика для создания <see cref="IDataSession"/>.
/// </summary>
public interface IDataSessionFactory
{
    /// <summary>
    /// Создает новый экземпляр сессии.
    /// </summary>
    IDataSession Create();
}
