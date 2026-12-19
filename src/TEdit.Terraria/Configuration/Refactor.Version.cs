using System;
using System.Collections.Generic;
using TEdit.Terraria.DataModel;

namespace TEdit.Terraria;

public sealed class VersionProfile
{
    public string GameVersion { get; }
    public string ConfigGameVersion { get; }

    // Tracks what we actually applied (handy for UI / warnings).
    public uint WorldVersion { get; }
    public uint ConfigVersion { get; }
    public bool IsExactMatch => WorldVersion == ConfigVersion;

    // Version-dependent limits
    public int TileCount { get; }
    public int WallCount { get; }
    public int NpcCount { get; }
    public int MaxItemId { get; }
    public int MaxBannerTypes { get; }
    public int MaxMoonId { get; }
    public int MaxChests => ConfigVersion >= 216 ? Configuration.DefaultMaxChests : 1000;
    public int MaxSigns => ConfigVersion >= 315 ? Configuration.DefaultMaxSigns : 1000;
    public int CavernLevelToBottomOfWorld => 478;
    public IReadOnlyList<bool> FrameImportantTiles { get; }
    public IReadOnlyList<int> FramedTileIds { get; }

    internal VersionProfile(SaveVersionData data, uint worldVersion, string gameVersion)
    {
        GameVersion = gameVersion;
        ConfigGameVersion = data.GameVersion;
        WorldVersion = worldVersion;
        ConfigVersion = (uint)data.SaveVersion;
        TileCount = data.MaxTileId + 1;
        WallCount = data.MaxWallId + 1;
        NpcCount = data.MaxNpcId + 1;
        MaxItemId = data.MaxItemId;
        MaxBannerTypes = data.MaxBannerTypes;
        MaxMoonId = data.MaxMoonId;
        FrameImportantTiles = Array.AsReadOnly(data.GetFrames());
        FramedTileIds = Configuration.Snapshot(data.FramedTileIds);
    }
}
