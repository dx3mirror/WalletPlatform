using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Reflection;
using WalletPlatform.IdentityService.Hosts.Migrations;
using WalletPlatform.IdentityService.Infrastructures.DataAccess.Contexts;
using WalletPlatform.Shared.Infrastructures.Migrations;
using WalletPlatform.Shared.Infrastructures.Migrations.Abstracts;

var app = Host.CreateDefaultBuilder(args)
    .ConfigureServices((hostContext, services) =>
    {
        var connectionString = hostContext.Configuration["ConnectionStrings:IdentityServiceDb"]
            ?? Environment.GetEnvironmentVariable("CONNECTION_STRING");

        services.AddDbContext<IdentityServiceDbContext>(dbContextBuilder =>
            dbContextBuilder.UseNpgsql(
                connectionString,
                b => b.MigrationsAssembly(Assembly.GetExecutingAssembly().FullName)));

        services.AddSingleton<IDatabaseMigrationService, DatabaseMigrationService>();
        services.AddSingleton<Startup>();
    })
    .Build();

var startup = app.Services.GetRequiredService<Startup>();
using var cts = new CancellationTokenSource();
await startup.StartMigrationsAsync(cts.Token);
