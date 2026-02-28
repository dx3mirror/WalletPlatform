namespace WalletPlatform.Shared.Contracts.Options;

/// <summary>
/// Настройки стенда/окружения (имя стенда для топиков и т.д.).
/// </summary>
public class StandOptions
{
    public const string SectionName = "Stand";

    public string StandName { get; set; } = "Default";
}
