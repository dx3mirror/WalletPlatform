using Microsoft.AspNetCore.Http;
using WalletPlatform.Shared.Runtime.Features.AppFeatures.Authorization.Instances.TrustedNetwork.Models;

namespace WalletPlatform.Shared.Runtime.Features.AppFeatures.Authorization.Instances.TrustedNetwork;

/// <summary>
/// Заглушка: всегда считает сеть доверенной (полный текст ошибки в ответе).
/// </summary>
public sealed class NoOpTrustedNetworkValidator : ITrustedNetworkValidator
{
    /// <inheritdoc />
    public TrustedNetworkValidationResult Validate(HttpRequest request) =>
        TrustedNetworkValidationResult.Success(null);
}
