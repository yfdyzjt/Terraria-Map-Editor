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

    private readonly Dictionary<string, int> _npcIds;
    private Dictionary<int, TileInfo> _tileById;
    private readonly Dictionary<int, WallInfo> _wallById;
    private readonly Dictionary<int, ItemInfo> _itemById;
    private readonly Dictionary<int, NpcInfo> _npcById;
    private readonly Dictionary<int, PrefixInfo> _prefixById;
    private readonly Dictionary<int, PaintInfo> _paintById;
    private readonly Dictionary<int, DyeInfo> _dyeById;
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
        Snapshot(Data.AnglerQuests.Select(q => new AnglerQuestInfo(q.QuestId, q.ItemId)));
    public IReadOnlyList<XmasDecoInfo> XmasStarToppers { get; } =
        Snapshot(Data.XmasStarToppers.Select(d => new XmasDecoInfo(d.Value, d.ItemId)));
    public IReadOnlyList<XmasDecoInfo> XmasGarlands { get; } =
        Snapshot(Data.XmasGarlands.Select(d => new XmasDecoInfo(d.Value, d.ItemId)));
    public IReadOnlyList<XmasDecoInfo> XmasBulbs { get; } =
        Snapshot(Data.XmasBulbs.Select(d => new XmasDecoInfo(d.Value, d.ItemId)));
    public IReadOnlyList<XmasDecoInfo> XmasLights { get; } =
        Snapshot(Data.XmasLights.Select(d => new XmasDecoInfo(d.Value, d.ItemId)));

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

    public TileInfo? GetTile(int id) => _tileById.GetValueOrDefault(id);
    public WallInfo? GetWall(int id) => _wallById.GetValueOrDefault(id);
    public ItemInfo? GetItem(int id) => _itemById.GetValueOrDefault(id);
    public NpcInfo? GetNpc(int id) => _npcById.GetValueOrDefault(id);
    public PrefixInfo? GetPrefix(int id) => _prefixById.GetValueOrDefault(id);
    public PaintInfo? GetPaint(int id) => _paintById.GetValueOrDefault(id);
    public DyeInfo? GetDye(int id) => _dyeById.GetValueOrDefault(id);
    public int? GetNpcId(string name) => _npcIds.TryGetValue(name, out var id) ? id : null;

    public int? GetPlaceItem(ContentKind kind, int id) => kind switch
    {
        ContentKind.Tile when Data.TileItemLookup.TryGetValue(id, out var item) => item,
        ContentKind.Wall when Data.WallItemLookup.TryGetValue(id, out var item) => item,
        _ => null
    };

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

    public IReadOnlyList<FrameInfo> GetFrames(ushort tileId) => GetTile(tileId)?.Frames ?? [];

    public FrameInfo? GetFrame(ushort tileId, short u, short v)
    {
        var tile = GetTile(tileId);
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

    public Configuration WithFrames(ushort tileId, IReadOnlyList<FrameInfo> frames)
    {
        var tile = GetTile(tileId) ?? throw new ArgumentOutOfRangeException(nameof(tileId));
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

    public Configuration WithSpriteOverride(ushort tileId, SpriteOverride value)
    {
        var source = GetTile(tileId) ?? throw new ArgumentOutOfRangeException(nameof(tileId));
        ArgumentNullException.ThrowIfNull(value);
        return Replace(source with
        {
            TreeMode = value.TreeMode, IsAnimated = value.IsAnimated,
            TextureGrid = value.TextureGrid, FrameGap = value.FrameGap,
            FrameSize = value.FrameSize is { Count: > 0 } ? Snapshot(value.FrameSize) : source.FrameSize,
            Frames = value.Frames == null ? source.Frames : CopyFrames(value.Frames)
        });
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

    public string? GetLocalizedFrameName(ushort tileId, short u, short v, string? locale = null) =>
        GetFrame(tileId, u, v) is { } frame ? GetLocalizedFrameName(GetTile(tileId)!, frame, locale) : null;

    /// <summary>Gets the localized display name for a tile frame style.</summary>
    public string GetLocalizedFrameName(TileInfo tile, FrameInfo frame, string? locale = null) =>
        Names(locale).GetLocalizedFrameName(tile, frame, LocalizedName(tile, locale ?? Locale));

    public MorphSettingsInfo GetMorphSettings(MorphMode mode) =>
        mode == MorphMode.GenerateBiome ? DestructiveMorphSettings : MorphSettings;

    private ContentDefinition? Definition(ContentKind kind, int id) => kind switch
    {
        ContentKind.Tile => GetTile(id),
        ContentKind.Wall => GetWall(id),
        ContentKind.Item => GetItem(id),
        ContentKind.Npc => GetNpc(id),
        ContentKind.Prefix => GetPrefix(id),
        ContentKind.Paint => GetPaint(id),
        ContentKind.Dye => GetDye(id),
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
        var name = value.IsMod ? value.Name : Names(locale).GetName(value);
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
        result.Tiles = Snapshot(Tiles.Select(x => x.Id == tile.Id ? tile : x));
        result._tileById = new(_tileById) { [tile.Id] = tile };
        return result;
    }

    internal static IReadOnlyList<T> Snapshot<T>(IEnumerable<T> values) =>
        Array.AsReadOnly(values.ToArray());
}
