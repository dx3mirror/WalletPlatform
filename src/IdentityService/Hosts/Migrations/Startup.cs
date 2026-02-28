using Microsoft.Extensions.Logging;
using WalletPlatform.IdentityService.Infrastructures.DataAccess.Contexts;
using WalletPlatform.Shared.Infrastructures.Migrations.Abstracts;

namespace WalletPlatform.IdentityService.Hosts.Migrations;

/// <summary>
/// Запуск миграций и сидинга БД IdentityService.
/// </summary>
internal sealed class Startup(IDatabaseMigrationService databaseMigrationService, ILoggerFactory loggerFactory)
{
    private readonly IDatabaseMigrationService _databaseMigrationService = databaseMigrationService
        ?? throw new ArgumentNullException(nameof(databaseMigrationService));
    private readonly ILoggerFactory _loggerFactory = loggerFactory
        ?? throw new ArgumentNullException(nameof(loggerFactory));

    /// <summary>
    /// Применяет миграции и выполняет сидинг для IdentityServiceDbContext.
    /// </summary>
    public async Task StartMigrationsAsync(CancellationToken cancellationToken)
    {
        var logger = _loggerFactory.CreateLogger<Startup>();
        await _databaseMigrationService.ExecuteMigrationsAsync<IdentityServiceDbContext>(logger, cancellationToken);
        await _databaseMigrationService.ExecuteSeedingAsync<IdentityServiceDbContext>(logger, cancellationToken);
    }
}
