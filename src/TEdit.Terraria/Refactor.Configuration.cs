using System;
using System.Collections.Generic;
using System.Linq;
using TEdit.Terraria.Loaders;

namespace TEdit.Terraria;

public sealed partial class Configuration
{
    public const string DesktopHeader = "relogic";
    public const string ChineseHeader = "xindong";

    private static readonly ConfigurationData Data = new();
    public static Configuration Default { get; } = new();

    public string Locale { get; private set; }
    public VersionProfile Version { get; private set; }

    private Configuration()
    {
        // Load data from TerrariaDataStore with locale from explicit parameter or current UI culture
        Locale = LocalizationLoader.GetLocaleFromCurrentCulture();
        Versions = Snapshot(Data.VersionManager.GameVersionToSaveVersion.Keys.Select(ResolveGameVersion));

        // Apply MAX config version at startup
        Version = ResolveVersion(LatestSupportedVersion);

        Tiles = Snapshot(Data.Tiles.Select(x => new TileInfo(x)));
        _tileById = Tiles.ToDictionary(x => x.Id);
        Walls = Snapshot(Data.Walls.Select(x => new WallInfo(x)));
        _wallById = Walls.ToDictionary(x => x.Id);
        Items = Snapshot(Data.Items.Select(x => new ItemInfo(x)));
        _itemById = Items.ToDictionary(x => x.Id);
        Npcs = Snapshot(Data.NpcById.Values.Select(x => new NpcInfo(x)));
        _npcById = Npcs.ToDictionary(x => x.Id);
        Prefixes = Snapshot(Data.Prefixes.Select(x => new PrefixInfo(x)));
        _prefixById = Prefixes.ToDictionary(x => x.Id);
        Paints = Snapshot(Data.Paints.Select(x => new PaintInfo(x)));
        _paintById = Paints.ToDictionary(x => x.Id);
        Dyes = Snapshot(Data.DyeColorById.Values.Select(x => new DyeInfo(x, GetItem(x.ItemId)?.Key)));
        _dyeById = Dyes.ToDictionary(x => x.Id);

        _npcIds = new(StringComparer.Ordinal);
        foreach (var npc in Npcs)
        {
            _npcIds[npc.Name] = npc.Id;
            if (npc.Key != null) _npcIds.TryAdd(npc.Key, npc.Id);
        }
    }

    /// <summary>
    /// Update limits for a specific WORLD version, clamping to the max config version if needed.
    /// Call this when a world is being loaded (optional).
    /// </summary>
    public Configuration WithVersion(uint worldVersion)
    {
        var result = (Configuration)MemberwiseClone();
        result.Version = ResolveVersion(worldVersion);
        return result;
    }

    public Configuration WithLocale(string locale)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(locale);
        var result = (Configuration)MemberwiseClone();
        result.Locale = locale;
        return result;
    }

    internal static IReadOnlyList<T> Snapshot<T>(IEnumerable<T> values) =>
        Array.AsReadOnly(values.ToArray());
}
