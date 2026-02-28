using Microsoft.Extensions.Options;

namespace WalletPlatform.Shared.Infrastructures.ClickHouse.Options;

internal sealed class ClickHouseOptionsValidator : IValidateOptions<ClickHouseOptions>
{
    public ValidateOptionsResult Validate(string? name, ClickHouseOptions options)
    {
        if (options is null)
        {
            return ValidateOptionsResult.Fail("ClickHouse options are not configured.");
        }

        if (string.IsNullOrWhiteSpace(options.Database))
        {
            return ValidateOptionsResult.Fail("ClickHouse:Database must be specified.");
        }

        if (options.CommandTimeoutSeconds <= 0)
        {
            return ValidateOptionsResult.Fail("ClickHouse:CommandTimeoutSeconds must be greater than zero.");
        }

        if (options.MaxConnectionsPerServer <= 0)
        {
            return ValidateOptionsResult.Fail("ClickHouse:MaxConnectionsPerServer must be greater than zero.");
        }

        return ValidateOptionsResult.Success;
    }
}
