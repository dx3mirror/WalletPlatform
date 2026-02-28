using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;

namespace WalletPlatform.Shared.Infrastructures.Postgres.Session;

/// <summary>
/// Фабрика сессии данных (scoped per request).
/// </summary>
public sealed class EntityFrameworkDataSessionFactory : IDataSessionFactory
{
    private readonly DbContext _dbContext;

    public EntityFrameworkDataSessionFactory(DbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IDataSession Create() => new EntityFrameworkDataSession(_dbContext);
}
