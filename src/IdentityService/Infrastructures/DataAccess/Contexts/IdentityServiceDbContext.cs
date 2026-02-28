using Microsoft.EntityFrameworkCore;

namespace WalletPlatform.IdentityService.Infrastructures.DataAccess.Contexts;

/// <summary>
/// Контекст БД IdentityService (Outbox и др.).
/// </summary>
/// <param name="options">Настройки контекста.</param>
public class IdentityServiceDbContext(DbContextOptions<IdentityServiceDbContext> options) : DbContext(options)
{
    /// <inheritdoc/>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        CustomModelBuilder.OnModelCreating(modelBuilder);
    }
}
