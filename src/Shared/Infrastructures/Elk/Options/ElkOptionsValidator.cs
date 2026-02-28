using Microsoft.Extensions.Options;

namespace WalletPlatform.Shared.Infrastructures.Elk.Options;

internal sealed class ElkOptionsValidator : IValidateOptions<ElkOptions>
{
    public ValidateOptionsResult Validate(string? name, ElkOptions options)
    {
        if (options is null)
        {
            return ValidateOptionsResult.Fail("Elk options are not configured.");
        }

        if (string.IsNullOrWhiteSpace(options.IndexPrefix))
        {
            return ValidateOptionsResult.Fail("Elk:IndexPrefix must be specified.");
        }

        if (options.TimeoutSeconds <= 0)
        {
            return ValidateOptionsResult.Fail("Elk:TimeoutSeconds must be greater than zero.");
        }

        if (options.MaxConnectionsPerServer <= 0)
        {
            return ValidateOptionsResult.Fail("Elk:MaxConnectionsPerServer must be greater than zero.");
        }

        bool hasApiKey = !string.IsNullOrWhiteSpace(options.ApiKey);
        bool hasUsername = !string.IsNullOrWhiteSpace(options.Username);
        bool hasPassword = !string.IsNullOrWhiteSpace(options.Password);

        if (hasApiKey && (hasUsername || hasPassword))
        {
            return ValidateOptionsResult.Fail("Elk auth must use either ApiKey or Username/Password, not both.");
        }

        if (hasUsername ^ hasPassword)
        {
            return ValidateOptionsResult.Fail("Elk basic auth requires both Username and Password.");
        }

        if (string.IsNullOrWhiteSpace(options.ConnectionString) &&
            string.IsNullOrWhiteSpace(options.ConnectionStringName))
        {
            return ValidateOptionsResult.Fail("Elk connection is missing. Set ConnectionString or ConnectionStringName.");
        }

        return ValidateOptionsResult.Success;
    }
}
