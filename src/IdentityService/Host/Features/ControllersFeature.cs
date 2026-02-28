using WalletPlatform.Shared.Runtime.Features.AppFeatures.Base;

namespace WalletPlatform.IdentityService.Host.Features;

/// <summary>
/// Фича маппинга контроллеров и эндпоинта ping.
/// </summary>
internal sealed class ControllersFeature : AppFeature
{
    /// <inheritdoc />
    public override void UseEndpoints(IEndpointRouteBuilder routeBuilder)
    {
        routeBuilder.MapControllers();
        routeBuilder.MapGet("/ping", () => "pong");
    }
}
