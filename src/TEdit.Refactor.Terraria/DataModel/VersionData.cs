using System.Collections.Immutable;

namespace TEdit.Refactor.Terraria.DataModel;

internal sealed class VersionCatalogData
{
    public Dictionary<string, uint> GameVersionToSaveVersion { get; init; } = [with(StringComparer.OrdinalIgnoreCase)];
    public ImmutableArray<VersionData> SaveVersions { get; init; } = [];
}

internal sealed class VersionData
{
    public int SaveVersion { get; init; }
    public string GameVersion { get; init; } = string.Empty;
    public int MaxTileId { get; init; }
    public int MaxWallId { get; init; }
    public int MaxItemId { get; init; }
    public int MaxNpcId { get; init; }
    public int MaxBannerTypes { get; init; }
    public int MaxChests { get; init; }
    public int MaxSigns { get; init; }
    public int MaxMoonId { get; init; }
    public ImmutableHashSet<int> FramedTileIds { get; init; } = [];
}
