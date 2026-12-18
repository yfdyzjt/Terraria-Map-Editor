#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using TEdit.Terraria.DataModel;

namespace TEdit.Terraria;

public sealed partial class Configuration
{
    public uint LatestSupportedVersion => (uint)Data.VersionManager.GetMaxVersion();
    public IReadOnlyList<VersionProfile> Versions { get; }

    public VersionProfile ResolveVersion(uint worldVersion)
    {
        var data = Data.VersionManager.GetData(Math.Min(worldVersion, LatestSupportedVersion));
        return new VersionProfile(data, worldVersion, data.GameVersion.TrimStart('v', 'V'));
    }

    public VersionProfile ResolveGameVersion(string gameVersion)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(gameVersion);
        var key = gameVersion.Trim();
        if (key.StartsWith("v", StringComparison.OrdinalIgnoreCase)) key = key[1..];
        var manager = Data.VersionManager;
        if (!manager.GameVersionToSaveVersion.TryGetValue(key, out uint version))
            throw new ArgumentException("Unknown game version.", nameof(gameVersion));
        return new VersionProfile(manager.GetDataForGameVersion(key), version, key);
    }

    // The editor defaults and its padded settings table are separate from the save format limits.
    public const int DefaultMaxChests = 8000;
    public const int DefaultMaxSigns = 32767;
    public const byte DefaultMaxMoons = 9;

    public IReadOnlyList<bool> SettingsTileFrameImportant
    {
        get
        {
            var arr = new bool[Version.TileCount + 1];
            var limit = Math.Min(Version.TileCount, Tiles.Count - 1);
            for (int i = 0; i <= limit; i++)
                arr[i] = Tiles[i].IsFramed;
            return Array.AsReadOnly(arr);
        }
    }
}

public sealed class VersionProfile
{
    public string GameVersion { get; }
    /// <summary>Original saveVersions entry, including its optional v prefix, before alias resolution.</summary>
    public string ConfigGameVersion { get; }
    public uint WorldVersion { get; }
    public uint ConfigVersion { get; }
    public bool IsExactMatch => WorldVersion == ConfigVersion;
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
