namespace WalletPlatform.Shared.Contracts.Options;

/// <summary>
/// Указывает имя секции конфигурации для привязки опций.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public sealed class ConfigurationOptionsAttribute : Attribute
{
    public string SectionName { get; }

    public ConfigurationOptionsAttribute(string sectionName)
    {
        SectionName = sectionName;
    }
}
