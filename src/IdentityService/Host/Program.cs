using WalletPlatform.IdentityService.Host.Extensions;
using WalletPlatform.Shared.Runtime.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Консоль всегда включена, уровень — из конфига (Logging:LogLevel). Фичи (Serilog) дополняют через Features:Logging:Serilog.
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(builder.Environment.IsDevelopment() ? LogLevel.Debug : LogLevel.Information);

builder.Services.RegistrarServices(builder.Host, builder.Logging, builder.Configuration);

builder.Host.UseDefaultServiceProvider((context, options) =>
{
    options.ValidateScopes = context.HostingEnvironment.IsDevelopment();
    options.ValidateOnBuild = true;
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseRouting();
app.UseLocalization();
app.UseRuntimeSteps(app.Environment);

app.Run();
