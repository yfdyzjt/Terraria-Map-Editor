using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using TEdit.Terraria.DataModel;
using TEdit.Terraria.Loaders;
using TEdit.Terraria.Objects;

namespace TEdit.Terraria;

public sealed partial class Configuration
{
    private readonly ConcurrentDictionary<string, Lazy<ConfigurationNames>> _names = new();

    private ConfigurationNames Names(string? locale)
    {
        locale ??= Locale;
        if (!LocalizationLoader.GetSupportedLocales().Contains(locale)) locale = "en-US";
        return _names.GetOrAdd(locale, key => new(() => new ConfigurationNames(Default, Data, key))).Value;
    }

    public string? GetLocalizedName(ContentKind kind, int id, string? locale = null) =>
        Definition(kind, id) is { } value ? LocalizedName(value, locale ?? Locale) : null;

    private string LocalizedName(ContentDefinition value, string locale)
    {
        var name = value.IsMod ? value.Name : Names(locale).GetName(value);
        return string.IsNullOrEmpty(name) ? value.Key ?? value.Name : name;
    }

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
}

internal sealed class ConfigurationNames
{
    private sealed class Entry(ContentDefinition value)
    {
        public int Id => value.Id;
        public string Name => value.Name;
        public string? Key => value.Key;

        /// <summary>Localized display name; falls back to <see cref="Name"/>.</summary>
        public string LocalizedName { get; set; } = value.Name;
    }

    private readonly Dictionary<string, string> _itemKeyByName = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<int, string> PrefixById = new();
    private readonly Dictionary<int, Entry> TileById;
    private readonly Dictionary<int, Entry> WallById;
    private readonly Dictionary<int, Entry> ItemById;
    private readonly Dictionary<int, Entry> NpcById;
    private readonly Dictionary<int, Entry> PaintById;

    // Localization
    public LocalizationData? Localization { get; }

    public ConfigurationNames(Configuration source, ConfigurationData store, string locale)
    {
        TileById = source.Tiles.ToDictionary(x => x.Id, x => new Entry(x));
        WallById = source.Walls.ToDictionary(x => x.Id, x => new Entry(x));
        ItemById = source.Items.ToDictionary(x => x.Id, x => new Entry(x));
        NpcById = source.Npcs.ToDictionary(x => x.Id, x => new Entry(x));
        PaintById = source.Paints.ToDictionary(x => x.Id, x => new Entry(x));
        if (locale == "en-US") return;
        Localization = LocalizationLoader.LoadLocalization(locale);
        ApplyLocalization(Localization, store);
    }

    public string GetName(ContentDefinition value) => value switch
    {
        TileInfo => TileById[value.Id].LocalizedName,
        WallInfo => WallById[value.Id].LocalizedName,
        ItemInfo => ItemById[value.Id].LocalizedName,
        NpcInfo => NpcById[value.Id].LocalizedName,
        PaintInfo => PaintById[value.Id].LocalizedName,
        DyeInfo => ItemById.GetValueOrDefault(value.Id)?.LocalizedName ?? value.Name,
        PrefixInfo => PrefixById.GetValueOrDefault(value.Id, value.Name),
        _ => value.Name
    };

    private void ApplyLocalization(LocalizationData data, ConfigurationData store)
    {
        var Items = ItemById.Values;
        var Tiles = TileById.Values;
        var Walls = WallById.Values;
        var Paints = PaintById.Values;
        var WallItemLookup = store.WallItemLookup;
        // Frame style / variant names arrive as display names; index item name -> key so they can resolve back.
        _itemKeyByName.Clear();
        foreach (var item in Items)
            if (!string.IsNullOrEmpty(item.Name) && !string.IsNullOrEmpty(item.Key))
                _itemKeyByName.TryAdd(item.Name, item.Key);

        // Build key→object lookups from the Key property on each model
        var itemsByKey = Items
            .Where(i => i.Key != null)
            .ToDictionary(i => i.Key!);
        var tilesByKey = Tiles
            .Where(t => t.Key != null)
            .ToDictionary(t => t.Key!);
        var wallsByKey = Walls
            .Where(w => w.Key != null)
            .ToDictionary(w => w.Key!);
        var npcsByKey = NpcById.Values
            .Where(n => n.Key != null)
            .ToDictionary(n => n.Key!);
        var prefixKeyToId = store.Prefixes
            .Where(p => p.Key != null)
            .ToDictionary(p => p.Key!, p => (byte)p.Id);

        // Display only: Name stays the English identity.
        foreach (var kv in data.Items)
            if (itemsByKey.TryGetValue(kv.Key, out var item))
                item.LocalizedName = kv.Value;

        // Apply tile names
        foreach (var kv in data.Tiles)
            if (tilesByKey.TryGetValue(kv.Key, out var tile))
                tile.LocalizedName = kv.Value;

        // Fallback for tiles not covered by data.Tiles
        foreach (var tile in Tiles)
        {
            if (tile.Key != null && data.Tiles.ContainsKey(tile.Key))
                continue;

            // A tile's key matching an item key names the same thing (e.g. DirtBlock). Category tiles
            // (Platforms, Herbs, Gems, ...) are placed by many items, so "the first placing item" is not
            // a valid name for them; those keep their English name until the locale data names them.
            // TEdit's frame_text_* resources are that naming data.
            if (tile.Key != null && data.Items.TryGetValue(tile.Key, out var tileName))
                tile.LocalizedName = tileName;
            else if (LocalizationUiLabels.Get(LocalizationUiLabels.FrameTextPrefix + tile.Name) is { } categoryName
                     && categoryName != tile.Name)
                tile.LocalizedName = categoryName;
        }

        // Apply wall names
        foreach (var kv in data.Walls)
            if (wallsByKey.TryGetValue(kv.Key, out var wall))
                wall.LocalizedName = kv.Value;

        // Fallback for walls not covered by data.Walls
        foreach (var wall in Walls)
        {
            if (wall.Key == null || data.Walls.ContainsKey(wall.Key))
                continue;

            if (data.Items.TryGetValue(wall.Key, out var wallName))
                wall.LocalizedName = wallName;
            else if (data.Items.TryGetValue(wall.Key + "Wall", out var wallNameWall))
                wall.LocalizedName = wallNameWall;
            // Walls the game's own language files never name come from TEdit's UI resources.
            else if (wall.Key == "None" && LocalizationUiLabels.Get(LocalizationUiLabels.WallSky) is { } sky)
                wall.LocalizedName = sky;
            else if (wall.Key == "UnbreakableBlockWall" && LocalizationUiLabels.Get(LocalizationUiLabels.WallUnbreakable) is { } unbreakable)
                wall.LocalizedName = unbreakable;
            else if (GetPlacingItemName(WallItemLookup, wall.Id) is { } itemName)
                wall.LocalizedName = itemName;
        }

        // Natural/unused variants have no game name; reuse the base wall's name + a TEdit UI marker.
        if (LocalizationUiLabels.Get(LocalizationUiLabels.WallNaturalFormat) is { } naturalFormat
            && LocalizationUiLabels.Get(LocalizationUiLabels.WallUnusedFormat) is { } unusedFormat)
        {
            var baseLocalizedByName = new Dictionary<string, string>();
            foreach (var wall in Walls)
                baseLocalizedByName.TryAdd(wall.Name, wall.LocalizedName);

            foreach (var wall in Walls)
            {
                string format;
                if (wall.Name.EndsWith(" (natural)", StringComparison.Ordinal))
                    format = naturalFormat;
                else if (wall.Name.EndsWith(" (unused)", StringComparison.Ordinal))
                    format = unusedFormat;
                else
                    continue;

                var baseEnglish = wall.Name[..wall.Name.LastIndexOf('(')].TrimEnd();
                if (baseLocalizedByName.TryGetValue(baseEnglish, out var baseLocalized) && baseLocalized != baseEnglish)
                    wall.LocalizedName = FormatOrFallback(format, baseLocalized, wall.Name);
            }
        }

        // Apply paint names. Paint 0 ("None") is not a game item, so it comes from TEdit's UI resources.
        foreach (var paint in Paints)
        {
            if (paint.Key == null)
            {
                // Legacy Illuminant (PaintID 31): no item carries it, but old worlds still store it.
                if (LocalizationUiLabels.Get(LocalizationUiLabels.FrameTextPrefix + paint.Name) is { } legacyPaint)
                    paint.LocalizedName = legacyPaint;
                continue;
            }

            if (data.Items.TryGetValue(paint.Key, out var paintName))
                paint.LocalizedName = paintName;
            else if (paint.Key == "None" && LocalizationUiLabels.Get(LocalizationUiLabels.PaintNone) is { } paintNone)
                paint.LocalizedName = paintNone;
        }

        // Display only: NpcIdByName / NpcNameById stay English for saves and scripts.
        foreach (var kv in data.Npcs)
            if (npcsByKey.TryGetValue(kv.Key, out var npc))
                npc.LocalizedName = kv.Value;

        // Apply prefix names
        foreach (var kv in data.Prefixes)
            if (prefixKeyToId.TryGetValue(kv.Key, out var id))
                PrefixById[id] = kv.Value;
    }

    /// <summary>Gets the display name of the item that places a tile or wall, if any.</summary>
    private string? GetPlacingItemName(Dictionary<int, int> lookup, int tileOrWallId) =>
        lookup.TryGetValue(tileOrWallId, out var itemId) && ItemById.TryGetValue(itemId, out var item)
            ? item.LocalizedName
            : null;

    /// <summary>Gets the localized name of a frame anchor (e.g. "Left") from TEdit's UI resources.</summary>
    public string GetLocalizedAnchor(FrameAnchor anchor) =>
        LocalizationUiLabels.Get(LocalizationUiLabels.AnchorPrefix + anchor) ?? anchor.ToString();

    private static string FormatOrFallback(string format, string value, string fallback)
    {
        try
        {
            return string.Format(format, value);
        }
        catch (FormatException)
        {
            return fallback;
        }
    }

    /// <summary>
    /// Resolves a sprite-style / biome-variant label from game data: item name, then tile name,
    /// falling back to the original (English) name when unmatched.
    /// </summary>
    public string GetLocalizedSpriteStyle(string name) =>
        Localization is { } loc ? ResolveStyleName(loc, name) : ResolveFrameText(name) ?? name;

    private string ResolveStyleName(LocalizationData loc, string name)
    {
        if (string.IsNullOrEmpty(name))
            return name;

        if (ResolveItemName(loc, name) is { } itemName)
            return itemName;
        if (loc.Tiles.TryGetValue(name, out var tileName))
            return tileName;
        if (ResolveFrameText(name) is { } frameText)
            return frameText;

        return name;
    }

    /// <summary>
    /// Translates a TEdit-made frame label (no game equivalent) through the application's UI resources.
    /// Lettered on/off variants ("B On") keep the letter and translate the state.
    /// </summary>
    private static string? ResolveFrameText(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return null;

        // A resource that still holds the English text (not yet translated) counts as unresolved, so the
        // name composer keeps its category label instead of treating the English text as a translation.
        if (LocalizationUiLabels.Get(LocalizationUiLabels.FrameTextPrefix + text) is { } label)
            return label == text ? null : label;

        int lastSpace = text.LastIndexOf(' ');
        if (lastSpace > 0 && lastSpace <= 2)
        {
            string state = text[(lastSpace + 1)..];
            if ((state == "On" || state == "Off")
                && LocalizationUiLabels.Get(LocalizationUiLabels.FrameTextPrefix + state) is { } stateLabel
                && stateLabel != state)
                return text[..lastSpace] + " " + stateLabel;
        }

        return null;
    }

    /// <summary>Frames without a real name: blank, the "Default" placeholder, or a bare legacy number.</summary>
    private static bool IsPlaceholderFrameName(string? name) =>
        string.IsNullOrWhiteSpace(name) || name == "Default" || name.All(char.IsDigit);

    /// <summary>Builds the full localized name for a tile frame style (base name, variant and anchor suffix).</summary>
    public string GetLocalizedFrameName(TileInfo tile, FrameInfo frame, string tileName)
    {
        if (Localization is not { } loc)
        {
            // English also uses display resources so abbreviated directions are expanded.
            bool useTileName = IsPlaceholderFrameName(frame.Name)
                && !string.IsNullOrWhiteSpace(tile.Name) && tile.Name != "Default";
            string englishName = useTileName ? tile.Name : ResolveFrameText(frame.Name) ?? frame.Name;
            if (!string.IsNullOrWhiteSpace(frame.Variety) && (!useTileName || frame.Variety != "None"))
                englishName += ": " + (ResolveFrameText(frame.Variety) ?? frame.Variety);
            return WithAnchor(englishName, frame);
        }

        // 1. Base name from the style lookup, falling back to the tile's own name for default frames.
        string baseName = ResolveStyleName(loc, frame.Name);
        if (baseName == frame.Name
            && IsPlaceholderFrameName(frame.Name)
            && !string.IsNullOrWhiteSpace(tileName) && tileName != "Default")
            baseName = tileName;

        // 2. Resolve the variant/style name (banners, paintings, trophies, direct style lookup and suffix variants).
        string? localizedVariety = null;
        bool varietyResolved = false;
        if (!string.IsNullOrWhiteSpace(frame.Variety) && frame.Variety != "None")
        {
            // Boss trophies: the variant is the full item name ("Moon Lord Trophy") or the boss name
            // ("Eye of Cthulhu" + " Trophy"). The item name is the whole display name; never prefix the category.
            if (frame.Name == "Boss Trophy"
                && (ResolveItemName(loc, frame.Variety) ?? ResolveItemName(loc, frame.Variety + " Trophy")) is { } trophyItem)
                return WithAnchor(trophyItem, frame);

            // Banners / paintings: the variant is the item name (e.g. Blue Slime Banner).
            if (ResolveItemName(loc, frame.Variety) is { } directItem)
            {
                // Painting tiles (keys Painting3X3/4X3/6X4/2X3/3X2) use the variant's item name as the full display
                // name (boss trophies on tile 240 are handled above).
                bool isPaintingTile = tile.Key?.StartsWith("Painting", StringComparison.Ordinal) == true;
                if (frame.Name.EndsWith("Banner", StringComparison.OrdinalIgnoreCase) ||
                    frame.Name == "Painting" || isPaintingTile)
                {
                    return WithAnchor(directItem, frame);
                }
                localizedVariety = directItem;
                varietyResolved = true;
            }
            // TEdit-made descriptors (platform/stair pieces, on/off states) from the UI resources.
            else if (ResolveFrameText(frame.Variety) is { } frameTextVal)
            {
                localizedVariety = frameTextVal;
                varietyResolved = true;
            }
            // Compound suffix pattern (e.g. split "Flat A" into "Flat" + " A").
            // Descriptors with no translation stay English.
            else if (ResolveVarietySuffix(loc, frame.Variety) is { } suffixVal)
            {
                localizedVariety = suffixVal;
                varietyResolved = true;
            }
            else
            {
                localizedVariety = frame.Variety;
            }
        }

        // 3. Compose the full name and append the anchor suffix.
        // An unresolved style name ("Rocket" on tile 216, "Painting" on the painting tiles) is a category
        // label rather than a display name: when its variant is localized, show the variant alone instead of
        // prefixing the untranslated English label.
        string name;
        if (varietyResolved && baseName == frame.Name)
        {
            name = localizedVariety!;
        }
        else
        {
            name = baseName;
            if (!string.IsNullOrWhiteSpace(localizedVariety))
                name += ": " + localizedVariety;
        }
        return WithAnchor(name, frame);
    }

    /// <summary>Appends the localized anchor suffix (e.g. " [Left]") when the frame has an anchor.</summary>
    private string WithAnchor(string name, FrameInfo frame) =>
        frame.Anchor == FrameAnchor.None ? name : $"{name} [{GetLocalizedAnchor(frame.Anchor)}]";

    /// <summary>Resolves a style/variant name to a localized item name (by item key, then directly by name).</summary>
    private string? ResolveItemName(LocalizationData loc, string name)
    {
        if (_itemKeyByName.TryGetValue(name, out var key) && loc.Items.TryGetValue(key, out var value))
            return value;
        if (loc.Items.TryGetValue(name, out var directValue))
            return directValue;
        // TEdit frame names that differ from the game's item name (kept as-is because they are identities).
        if (FrameItemNameAliases.TryGetValue(name, out var itemName)
            && _itemKeyByName.TryGetValue(itemName, out var aliasKey)
            && loc.Items.TryGetValue(aliasKey, out var aliasValue))
            return aliasValue;
        return null;
    }

    /// <summary>Display-only aliases from TEdit frame names to the game's English item names.</summary>
    private static readonly Dictionary<string, string> FrameItemNameAliases = new(StringComparer.Ordinal)
    {
        ["Spooky Platform"] = "Spooky Wood Platform",
        ["Dynasty Platform"] = "Dynasty Wood Platform",
        ["Pillagin Me Pixels"] = "Pillagin' Me Pixels",
        ["Presents"] = "Present",
        ["Party Presents"] = "Party Present",
        ["Books"] = "Book",
        ["Tombstones"] = "Tombstone",
        ["Catacombs"] = "Catacomb",
    };

    /// <summary>Resolves by base name + variant suffix (e.g. split 'Flat A' into 'Flat' + ' A').</summary>
    private string? ResolveVarietySuffix(LocalizationData loc, string variety)
    {
        int lastSpace = variety.LastIndexOf(' ');
        if (lastSpace <= 0)
            return null;

        string basePart = variety[..lastSpace];
        var resolved = ResolveItemName(loc, basePart);
        return resolved is null ? null : resolved + variety[lastSpace..];
    }
}
