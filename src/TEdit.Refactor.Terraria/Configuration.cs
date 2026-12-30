using TEdit.Refactor.Terraria.DataModel;

namespace TEdit.Refactor.Terraria;

public sealed class Configuration
{
    internal Configuration(ConfigurationData data, VersionData version,
        uint worldVersion, string gameVersion, string locale)
    {
        Data = data;
        Version = version;
        WorldVersion = worldVersion;
        GameVersion = gameVersion;
        Locale = locale;
    }

    internal ConfigurationData Data { get; }

    public uint WorldVersion { get; }
    public string GameVersion { get; }
    public VersionData Version { get; }
    public bool IsExactMatch => WorldVersion == Version.SaveVersion;
    public string Locale { get; }
}
