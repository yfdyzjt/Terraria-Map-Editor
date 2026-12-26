using TEdit.Refactor.Terraria.DataModel;

namespace TEdit.Refactor.Terraria;

public sealed class VersionProfile
{
    private readonly VersionData _data;

    internal VersionProfile(VersionData data, uint worldVersion, string gameVersion)
    {
        _data = data;
        WorldVersion = worldVersion;
        GameVersion = gameVersion;
    }

    public uint WorldVersion { get; }
    public string GameVersion { get; }
    public uint ConfigVersion => (uint)_data.SaveVersion;
    public string ConfigGameVersion => _data.GameVersion;
    public bool IsExactMatch => WorldVersion == ConfigVersion;

    public int MaxTileId => _data.MaxTileId;
    public int MaxWallId => _data.MaxWallId;
    public int MaxItemId => _data.MaxItemId;

    public int TileCount => MaxTileId + 1;
    public int WallCount => MaxWallId + 1;
    public int NpcCount => _data.MaxNpcId + 1;

    internal int MaxBannerTypes => _data.MaxBannerTypes;
    internal int MaxChests => _data.MaxChests;
    internal int MaxSigns => _data.MaxSigns;
    internal int MaxMoonId => _data.MaxMoonId;
}
