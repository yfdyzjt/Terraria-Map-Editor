using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using TEdit.Common;
using TEdit.Terraria.DataModel;
using TEdit.Terraria.Loaders;
using TEdit.Terraria.Objects;

namespace TEdit.Terraria;

public sealed class Configuration
{
    public const string DesktopHeader = "relogic";
    public const string ChineseHeader = "xindong";

    // Baseline fallbacks ONLY (used if config files are missing/broken).
    public const int DefaultMaxChests = 8000;
    public const int DefaultMaxSigns = 32767;
    public const byte DefaultMaxMoons = 9;

    private static readonly ConfigurationData Data = new();
    public static Configuration Default { get; } = new();

    private readonly Dictionary<string, NpcType> _npcTypes;
    private Dictionary<TileType, TileInfo> _tileByType;
    private readonly Dictionary<WallType, WallInfo> _wallByType;
    private readonly Dictionary<ItemType, ItemInfo> _itemByType;
    private readonly Dictionary<NpcType, NpcInfo> _npcByType;
    private readonly Dictionary<PrefixType, PrefixInfo> _prefixByType;
    private readonly Dictionary<PaintType, PaintInfo> _paintByType;
    private readonly Dictionary<ItemType, DyeInfo> _dyeByType;
    private readonly ConcurrentDictionary<string, Lazy<ConfigurationNames>> _names = new();

    public string Locale { get; private set; }
    public VersionProfile Version { get; private set; }
    public uint LatestSupportedVersion => (uint)Data.VersionManager.GetMaxVersion();
    public IReadOnlyList<VersionProfile> Versions { get; }

    public IReadOnlyList<TileInfo> Tiles { get; private set; }
    public IReadOnlyList<WallInfo> Walls { get; }
    public IReadOnlyList<ItemInfo> Items { get; }
    public IReadOnlyList<NpcInfo> Npcs { get; }
    public IReadOnlyList<PrefixInfo> Prefixes { get; }
    public IReadOnlyList<PaintInfo> Paints { get; }
    public IReadOnlyList<DyeInfo> Dyes { get; }

    public IReadOnlyDictionary<string, TEditColor> GlobalColors { get; } = Data.GlobalColors.AsReadOnly();
    public IReadOnlyDictionary<string, SecretSeedInfo> SecretSeedByCode { get; } = Data.SecretSeedByCode
        .ToDictionary(x => x.Key, x => new SecretSeedInfo(x.Value.Id, x.Value.Code)).AsReadOnly();

    public BackgroundStylesInfo BackgroundStyles { get; } = new(Data.BackgroundStyles);
    public IReadOnlyList<AnglerQuestInfo> AnglerQuests { get; } =
        Snapshot(Data.AnglerQuests.Select(q => new AnglerQuestInfo((AnglerQuestType)q.QuestId, (ItemType)q.ItemId)));
    public IReadOnlyList<XmasDecoInfo> XmasStarToppers { get; } =
        Snapshot(Data.XmasStarToppers.Select(d => new XmasDecoInfo(d.Value, (ItemType)d.ItemId)));
    public IReadOnlyList<XmasDecoInfo> XmasGarlands { get; } =
        Snapshot(Data.XmasGarlands.Select(d => new XmasDecoInfo(d.Value, (ItemType)d.ItemId)));
    public IReadOnlyList<XmasDecoInfo> XmasBulbs { get; } =
        Snapshot(Data.XmasBulbs.Select(d => new XmasDecoInfo(d.Value, (ItemType)d.ItemId)));
    public IReadOnlyList<XmasDecoInfo> XmasLights { get; } =
        Snapshot(Data.XmasLights.Select(d => new XmasDecoInfo(d.Value, (ItemType)d.ItemId)));

    // Build BestiaryConfiguration from store data
    public BestiaryInfo Bestiary { get; } = new(Data.Bestiary);

    public MorphSettingsInfo MorphSettings { get; } = new(Data.Morphs);
    public MorphSettingsInfo DestructiveMorphSettings { get; } = new(Data.DestructiveMorphs ?? Data.Morphs);

    public IReadOnlyList<bool> SettingsTileFrameImportant
    {
        get
        {
            // Rebuild to match TileCount and avoid out-of-range.
            var arr = new bool[Version.TileCount + 1];

            // TileProperties must already be loaded from settings.xml for this to be useful.
            // Clamp to what we actually have.
            var limit = Math.Min(Version.TileCount, Tiles.Count - 1);
            for (int i = 0; i <= limit; i++)
                arr[i] = Tiles[i].IsFramed;
            return Array.AsReadOnly(arr);
        }
    }

    private Configuration()
    {
        // Load data from TerrariaDataStore with locale from explicit parameter or current UI culture
        Locale = LocalizationLoader.GetLocaleFromCurrentCulture();
        Versions = Snapshot(Data.VersionManager.GameVersionToSaveVersion.Keys.Select(ResolveGameVersion));

        // Apply MAX config version at startup
        Version = ResolveVersion(LatestSupportedVersion);

        Tiles = Snapshot(Data.Tiles.Select(x => new TileInfo(x)));
        _tileByType = Tiles.ToDictionary(x => x.Type!.Value);
        Walls = Snapshot(Data.Walls.Select(x => new WallInfo(x)));
        _wallByType = Walls.ToDictionary(x => x.Type);
        Items = Snapshot(Data.Items.Select(x => new ItemInfo(x)));
        _itemByType = Items.ToDictionary(x => x.Type);
        Npcs = Snapshot(Data.NpcByType.Values.Select(x => new NpcInfo(x)));
        _npcByType = Npcs.ToDictionary(x => x.Type);
        Prefixes = Snapshot(Data.Prefixes.Select(x => new PrefixInfo(x)));
        _prefixByType = Prefixes.ToDictionary(x => x.Type);
        Paints = Snapshot(Data.Paints.Select(x => new PaintInfo(x)));
        _paintByType = Paints.ToDictionary(x => x.Type);
        Dyes = Snapshot(Data.DyeColorByType.Values.Select(x => new DyeInfo(x, GetItem((ItemType)x.ItemId)?.Key)));
        _dyeByType = Dyes.ToDictionary(x => x.Type);

        _npcTypes = new(StringComparer.Ordinal);
        foreach (var npc in Npcs)
        {
            _npcTypes[npc.Name] = npc.Type;
            if (npc.Key != null) _npcTypes.TryAdd(npc.Key, npc.Type);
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

    public TileInfo? GetTile(TileType type) => _tileByType.GetValueOrDefault(type);
    public WallInfo? GetWall(WallType type) => _wallByType.GetValueOrDefault(type);
    public ItemInfo? GetItem(ItemType type) => _itemByType.GetValueOrDefault(type);
    public NpcInfo? GetNpc(NpcType type) => _npcByType.GetValueOrDefault(type);
    public PrefixInfo? GetPrefix(PrefixType type) => _prefixByType.GetValueOrDefault(type);
    public PaintInfo? GetPaint(PaintType type) => _paintByType.GetValueOrDefault(type);
    public DyeInfo? GetDye(ItemType type) => _dyeByType.GetValueOrDefault(type);
    public NpcType? GetNpcType(string name) => _npcTypes.TryGetValue(name, out var type) ? type : null;

    public ItemType? GetPlaceItem(TileType type) =>
        Data.TileItemLookup.TryGetValue(type, out var item) ? item : null;

    public ItemType? GetPlaceItem(WallType type) =>
        Data.WallItemLookup.TryGetValue(type, out var item) ? item : null;

    public TEditColor? GetColor(ContentKind kind, int id, int style = 0) => Definition(kind, id) switch
    {
        TileInfo tile when tile.Frames != null && (uint)style < tile.Frames.Count &&
            tile.Frames[style].Color.A != 0 => tile.Frames[style].Color,
        TileInfo tile => tile.Color,
        WallInfo wall => wall.Color,
        PaintInfo paint => paint.Color,
        DyeInfo dye => dye.Color,
        ItemInfo item => item.RarityColor,
        _ => null
    };

    public ContentInfo? Get(ContentKind kind, int id) => Definition(kind, id) is { } value
        ? new(kind, id, value.Key, LocalizedName(value, Locale)) : null;

    public IEnumerable<ContentInfo> Search(ContentKind kind, string text, string? locale = null)
    {
        IEnumerable<ContentDefinition> entries = kind switch
        {
            ContentKind.Tile => Tiles,
            ContentKind.Wall => Walls,
            ContentKind.Item => Items,
            ContentKind.Npc => Npcs,
            ContentKind.Prefix => Prefixes,
            ContentKind.Paint => Paints,
            ContentKind.Dye => Dyes,
            _ => []
        };
        foreach (var value in entries)
        {
            var name = LocalizedName(value, locale ?? Locale);
            if (value.Key?.Contains(text, StringComparison.OrdinalIgnoreCase) == true ||
                name.Contains(text, StringComparison.OrdinalIgnoreCase))
                yield return new(kind, value.Id, value.Key, name);
        }
    }

    public IReadOnlyList<FrameInfo> GetFrames(TileType tileType) => GetTile(tileType)?.Frames ?? [];

    public FrameInfo? GetFrame(TileType tileType, short u, short v)
    {
        var tile = GetTile(tileType);
        if (tile?.Frames == null) return null;

        // Compare in world UV space — SpriteItem.UV values from tiles.json
        // are world UVs, and the incoming uv from tile data is also world UV.
        // Converting to render UV here would break wrapped sprites where
        // V > WrapThreshold (e.g., tile 93 lamps).
        foreach (var frame in tile.Frames)
        {
            var bounds = tile.Bounds(frame);
            if (u >= frame.UV.X && v >= frame.UV.Y && u < bounds.Right && v < bounds.Bottom)
                return frame;
        }
        return null;
    }

    public Configuration WithFrames(TileType tileType, IReadOnlyList<FrameInfo> frames)
    {
        var tile = GetTile(tileType) ?? throw new ArgumentOutOfRangeException(nameof(tileType));
        ArgumentNullException.ThrowIfNull(frames);
        if (frames.Count == 0) throw new ArgumentException("Expected at least one frame.", nameof(frames));
        for (int i = 0; i < frames.Count; i++)
        {
            var f = frames[i];
            if (f.Style != i || f.Size.X <= 0 || f.Size.Y <= 0)
                throw new ArgumentException("Invalid frame style or dimensions.", nameof(frames));
            var a = tile.Bounds(f);
            for (int j = 0; j < i; j++)
            {
                var previous = frames[j];
                var b = tile.Bounds(previous);
                if (f.UV.X < b.Right && f.UV.Y < b.Bottom && previous.UV.X < a.Right && previous.UV.Y < a.Bottom)
                    throw new ArgumentException("Overlapping frames.", nameof(frames));
            }
        }
        return Replace(tile with { Frames = CopyFrames(frames) });
    }

    public string? GetLocalizedName(ContentKind kind, int id, string? locale = null) =>
        Definition(kind, id) is { } value ? LocalizedName(value, locale ?? Locale) : null;

    // Apply bestiary NPC names
    public string? GetLocalizedBestiaryName(string bestiaryId, string? locale = null) =>
        Bestiary.NpcData.TryGetValue(bestiaryId, out var entry)
            ? Names(locale).Localization?.Npcs.GetValueOrDefault(bestiaryId) ?? entry.Name : null;

    /// <summary>Gets the localized frame-anchor name (e.g. "左") from localization data.</summary>
    public string GetLocalizedAnchor(FrameAnchor anchor) => Names(Locale).GetLocalizedAnchor(anchor);

    /// <summary>Resolves a supplemental sprite-style / biome-variant label from localization data, falling back to the key.</summary>
    public string GetLocalizedSpriteStyle(string name, string? locale = null) => Names(locale).GetLocalizedSpriteStyle(name);

    public string? GetLocalizedFrameName(TileType tileType, short u, short v, string? locale = null) =>
        GetFrame(tileType, u, v) is { } frame ? GetLocalizedFrameName(GetTile(tileType)!, frame, locale) : null;

    /// <summary>Gets the localized display name for a tile frame style.</summary>
    public string GetLocalizedFrameName(TileInfo tile, FrameInfo frame, string? locale = null) =>
        Names(locale).GetLocalizedFrameName(tile, frame, LocalizedName(tile, locale ?? Locale));

    public MorphSettingsInfo GetMorphSettings(MorphMode mode) =>
        mode == MorphMode.GenerateBiome ? DestructiveMorphSettings : MorphSettings;

    private ContentDefinition? Definition(ContentKind kind, int id) => kind switch
    {
        ContentKind.Tile when (uint)id <= ushort.MaxValue => GetTile((TileType)id),
        ContentKind.Wall when (uint)id <= ushort.MaxValue => GetWall((WallType)id),
        ContentKind.Item => GetItem((ItemType)id),
        ContentKind.Npc => GetNpc((NpcType)id),
        ContentKind.Prefix when (uint)id <= byte.MaxValue => GetPrefix((PrefixType)id),
        ContentKind.Paint when (uint)id <= byte.MaxValue => GetPaint((PaintType)id),
        ContentKind.Dye => GetDye((ItemType)id),
        _ => null
    };

    private ConfigurationNames Names(string? locale)
    {
        locale ??= Locale;
        if (!LocalizationLoader.GetSupportedLocales().Contains(locale)) locale = "en-US";
        return _names.GetOrAdd(locale, key => new(() => new ConfigurationNames(Default, Data, key))).Value;
    }

    private string LocalizedName(ContentDefinition value, string locale)
    {
        var name = Names(locale).GetName(value);
        return string.IsNullOrEmpty(name) ? value.Key ?? value.Name : name;
    }

    private static IReadOnlyList<FrameInfo> CopyFrames(IReadOnlyList<FrameInfo> frames) =>
        Snapshot(frames.Select((frame, index) => frame with
        {
            Style = index,
            SourceRect = frame.SourceRect == null ? null : Snapshot(frame.SourceRect),
            OffsetPx = frame.OffsetPx == null ? null : Snapshot(frame.OffsetPx)
        }));

    private Configuration Replace(TileInfo tile)
    {
        var result = (Configuration)MemberwiseClone();
        result.Tiles = Snapshot(Tiles.Select(x => x.Type == tile.Type ? tile : x));
        result._tileByType = new(_tileByType) { [tile.Type!.Value] = tile };
        return result;
    }

    internal static IReadOnlyList<T> Snapshot<T>(IEnumerable<T> values) =>
        Array.AsReadOnly(values.ToArray());
}
