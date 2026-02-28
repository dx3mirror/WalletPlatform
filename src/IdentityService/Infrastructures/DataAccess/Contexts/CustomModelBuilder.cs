using Microsoft.EntityFrameworkCore;
using WalletPlatform.Shared.Infrastructures.Outbox;
using WalletPlatform.Shared.Infrastructures.Postgres.Configurations;

namespace WalletPlatform.IdentityService.Infrastructures.DataAccess.Contexts;

/// <summary>
/// Сборщик модели EF для IdentityServiceDbContext.
/// </summary>
public static class CustomModelBuilder
{
    public static void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new OutboxMessageConfiguration());
        modelBuilder.SetDateTimeOffsetToUtc();
    }
}
