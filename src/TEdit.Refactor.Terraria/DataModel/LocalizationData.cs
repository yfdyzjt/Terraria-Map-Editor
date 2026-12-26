using System.Collections.Immutable;

namespace TEdit.Refactor.Terraria.DataModel;

internal sealed class LocalizationCatalogData
{
    public ImmutableArray<string> SupportedLocales { get; init; } = [];
    public Dictionary<string, string> CultureMapping { get; init; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, string> FrameItemNameAliases { get; init; } = new(StringComparer.Ordinal);
}

/// <summary>
/// Localization data using string const-name keys (e.g., "IronPickaxe", "BlueSlime").
/// </summary>
internal sealed class LocalizationData
{
    public Dictionary<string, string> Items { get; init; } = new();

    public Dictionary<string, BuffLocalizationData> Buffs { get; init; } = new();

    public Dictionary<string, string> Npcs { get; init; } = new();

    public Dictionary<string, string> Prefixes { get; init; } = new();

    public Dictionary<string, string> Tiles { get; init; } = new();

    public Dictionary<string, string> Walls { get; init; } = new();

    public Dictionary<string, string> FrameLabels { get; init; } = new();
}

internal sealed class BuffLocalizationData
{
    public string Name { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;
}
