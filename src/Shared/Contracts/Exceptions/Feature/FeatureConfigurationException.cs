namespace WalletPlatform.Shared.Contracts.Exceptions.Feature;

/// <summary>
/// Исключение при ошибке конфигурации фичи.
/// </summary>
public class FeatureConfigurationException : Exception
{
    public FeatureConfigurationException(string message) : base(message) { }

    public FeatureConfigurationException(string message, Exception inner) : base(message, inner) { }

    public FeatureConfigurationException() : base()
    {
    }
}
