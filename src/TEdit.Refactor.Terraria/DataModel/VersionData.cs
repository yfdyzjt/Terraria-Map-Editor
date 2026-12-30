using System.Collections.Immutable;

namespace TEdit.Refactor.Terraria.DataModel;

internal sealed class VersionCatalogData
{
    public Dictionary<string, uint> GameVersionToSaveVersion { get; init; } = [with(StringComparer.OrdinalIgnoreCase)];
    public ImmutableArray<VersionRowData> SaveVersions { get; init; } = [];
}

internal sealed class VersionRowData
{
    public int SaveVersion { get; init; }
    public string GameVersion { get; init; } = string.Empty;
    public int MaxTileId { get; init; }
    public int MaxWallId { get; init; }
    public int MaxItemId { get; init; }
    public int MaxNpcId { get; init; }
    public int? MaxBannerTypes { get; init; }
    public int? MaxChests { get; init; }
    public int? MaxSigns { get; init; }
    public int MaxMoonId { get; init; }
    public ImmutableArray<int> FramedTileIds { get; init; } = [];
}

public sealed class VersionData
{
    internal VersionData(VersionRowData row, int maxBannerTypes, int maxChests, int maxSigns,
        ImmutableArray<bool> tileFrameImportant)
    {
        SaveVersion = checked((uint)row.SaveVersion);
        GameVersion = row.GameVersion;
        MaxTileId = row.MaxTileId;
        MaxWallId = row.MaxWallId;
        MaxItemId = row.MaxItemId;
        MaxNpcId = row.MaxNpcId;
        MaxMoonId = row.MaxMoonId;
        MaxBannerTypes = maxBannerTypes;
        MaxChests = maxChests;
        MaxSigns = maxSigns;
        TileFrameImportant = tileFrameImportant;
    }

    public uint SaveVersion { get; }
    public string GameVersion { get; }

    public int MaxTileId { get; }
    public int MaxWallId { get; }
    public int MaxItemId { get; }
    private int MaxNpcId { get; }

    public int TileCount => MaxTileId + 1;
    public int WallCount => MaxWallId + 1;
    public int NpcCount => MaxNpcId + 1;

    internal int MaxBannerTypes { get; }
    internal int MaxChests { get; }
    internal int MaxSigns { get; }
    internal int MaxMoonId { get; }
    internal ImmutableArray<bool> TileFrameImportant { get; }
}
