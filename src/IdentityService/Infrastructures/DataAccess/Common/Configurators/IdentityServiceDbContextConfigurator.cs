using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using WalletPlatform.IdentityService.Infrastructures.DataAccess.Contexts;
using WalletPlatform.Shared.Infrastructures.Postgres.Configurators;

namespace WalletPlatform.IdentityService.Infrastructures.DataAccess.Common.Configurators;

/// <summary>
/// Конфигуратор контекста БД IdentityService (строка подключения, опции Npgsql).
/// </summary>
public class IdentityServiceDbContextConfigurator : BaseDbContextConfigurator<IdentityServiceDbContext>
{
    public IdentityServiceDbContextConfigurator(IConfiguration configuration, ILoggerFactory loggerFactory)
        : base(configuration, loggerFactory)
    {
    }

    /// <inheritdoc />
    protected override string ConnectionStringName => "IdentityServiceDb";
}
