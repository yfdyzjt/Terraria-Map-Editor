using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using TEdit.Common;
using TEdit.Geometry;
using TEdit.Terraria.DataModel;
using TEdit.Terraria.Loaders;
using TEdit.Terraria.Objects;

namespace TEdit.Terraria;

internal sealed class ConfigurationData
{
    public List<TileData> Tiles { get; } = [];
    public List<WallData> Walls { get; } = [];
    public List<ItemProperty> Items { get; } = [];
    public List<PaintProperty> Paints { get; } = [];

    // Prefix data for key resolution during localization
    public List<PrefixData> Prefixes { get; private set; } = [];

    // Indexed lookups
    public Dictionary<ItemType, ItemProperty> ItemByType { get; } = new();
    public Dictionary<NpcType, NpcData> NpcByType { get; } = new();
    public Dictionary<string, TEditColor> GlobalColors { get; } = new();
    public Dictionary<string, SecretSeedProperty> SecretSeedByCode { get; } = new();

    // Reverse lookups: tile/wall ID → first item ID that places it
    public Dictionary<TileType, ItemType> TileItemLookup { get; } = new();
    public Dictionary<WallType, ItemType> WallItemLookup { get; } = new();

    // Dye color lookup (item ID → static tint color)
    public Dictionary<ItemType, DyeProperty> DyeColorByType { get; } = new();

    // Angler Quest fish
    public List<AnglerQuestProperty> AnglerQuests { get; } = new();

    // Christmas tree decorations (V bit-field value → item)
    public List<XmasDecoProperty> XmasStarToppers { get; } = new();
    public List<XmasDecoProperty> XmasGarlands { get; } = new();
    public List<XmasDecoProperty> XmasBulbs { get; } = new();
    public List<XmasDecoProperty> XmasLights { get; } = new();

    // Version management
    public DataModel.SaveVersionManager VersionManager { get; private set; } = null!;
    public BestiaryNpcConfiguration Bestiary { get; private set; } = null!;
    public DataModel.MorphConfiguration Morphs { get; private set; } = null!;
    public DataModel.MorphConfiguration DestructiveMorphs { get; private set; } = null!;
    public DataModel.BackgroundStyleConfiguration BackgroundStyles { get; private set; } = null!;

    /// <summary>
    /// Initialize the data store from embedded resources or a filesystem data path.
    /// </summary>
    public ConfigurationData() => LoadAll(null);

    private void LoadAll(string? dataPath)
    {
        // Load tiles directly to TileProperty
        try
        {
            var tiles = JsonDataLoader.LoadListFromResource<TileData>("tiles.json", dataPath);
            Tiles.AddRange(tiles);
        }
        catch (FileNotFoundException) { /* optional file */ }

        // Load walls directly to WallProperty
        try
        {
            var walls = JsonDataLoader.LoadListFromResource<WallData>("walls.json", dataPath);
            Walls.AddRange(walls);
        }
        catch (FileNotFoundException) { }

        // Load items directly to ItemProperty
        try
        {
            var items = JsonDataLoader.LoadListFromResource<ItemProperty>("items.json", dataPath);
            PopulateItems(items);
        }
        catch (FileNotFoundException) { }

        // Load NPCs (still uses NpcData as it's simple)
        try
        {
            var npcs = JsonDataLoader.LoadListFromResource<NpcData>("npcs.json", dataPath);
            PopulateNpcs(npcs);
        }
        catch (FileNotFoundException) { }

        // Load paints directly to PaintProperty
        try
        {
            var paints = JsonDataLoader.LoadListFromResource<PaintProperty>("paints.json", dataPath);
            Paints.AddRange(paints);
        }
        catch (FileNotFoundException) { }

        // Load prefixes
        try
        {
            var prefixes = JsonDataLoader.LoadListFromResource<PrefixData>("prefixes.json", dataPath);
            Prefixes = prefixes;
        }
        catch (FileNotFoundException) { }

        // Load global colors
        try
        {
            var colors = JsonDataLoader.LoadListFromResource<GlobalColorEntry>("globalColors.json", dataPath);
            PopulateGlobalColors(colors);
        }
        catch (FileNotFoundException) { }

        // Load version manager
        try
        {
            using var stream = JsonDataLoader.GetDataStream("versions.json", dataPath);
            VersionManager = DataModel.SaveVersionManager.Load(stream);
        }
        catch (FileNotFoundException) { }

        // Load bestiary
        try
        {
            var bestiary = JsonDataLoader.LoadFromResource<BestiaryNpcConfiguration>("bestiaryNpcs.json", dataPath);
            Bestiary = bestiary;
        }
        catch (FileNotFoundException) { }

        // Load morph configuration
        try
        {
            using var stream = JsonDataLoader.GetDataStream("morphBiomes.json", dataPath);
            Morphs = DataModel.MorphConfiguration.Load(stream);
        }
        catch (FileNotFoundException) { }

        // Keep the original broad profile intact for explicit biome generation.
        // Safe conversion uses the independently validated morphBiomes.json profile.
        try
        {
            using var stream = JsonDataLoader.GetDataStream("morphBiomes.generate.json", dataPath);
            DestructiveMorphs = DataModel.MorphConfiguration.Load(stream);
        }
        catch (FileNotFoundException)
        {
            DestructiveMorphs = Morphs;
        }

        // Load background styles
        try
        {
            using var stream = JsonDataLoader.GetDataStream("backgroundStyles.json", dataPath);
            BackgroundStyles = DataModel.BackgroundStyleConfiguration.Load(stream);
        }
        catch (FileNotFoundException) { }

        // Load dye color data
        try
        {
            var dyes = JsonDataLoader.LoadListFromResource<DyeProperty>("dyes.json", dataPath);
            PopulateDyes(dyes);
        }
        catch (FileNotFoundException) { }

        // Load secret seed codes
        try
        {
            var secretSeeds = JsonDataLoader.LoadListFromResource<SecretSeedProperty>("secretSeeds.json", dataPath);
            PopulateSecretSeeds(secretSeeds);
        }
        catch (FileNotFoundException) { }

        ResolveRarityColors();
    }

    private void ResolveRarityColors()
    {
        foreach (var item in Items)
        {
            if (GlobalColors.TryGetValue("Rarity_" + item.Rarity, out var color))
                item.RarityColor = color;
        }
    }

    private void PopulateItems(List<ItemProperty> items)
    {
        Items.Clear();
        ItemByType.Clear();
        TileItemLookup.Clear();
        WallItemLookup.Clear();

        foreach (var item in items)
        {
            Items.Add(item);
            ItemByType[(ItemType)item.Id] = item;

            // Build reverse lookups: tile/wall → first item that places it
            if (item.CreateTile.HasValue)
                TileItemLookup.TryAdd(checked((TileType)item.CreateTile.Value), (ItemType)item.Id);
            if (item.CreateWall.HasValue)
                WallItemLookup.TryAdd(checked((WallType)item.CreateWall.Value), (ItemType)item.Id);
        }
        PopulateAnglerQuests();
        PopulateXmasDecorations();
    }

    private void PopulateDyes(List<DyeProperty> dyes)
    {
        DyeColorByType.Clear();
        foreach (var dye in dyes)
            DyeColorByType[(ItemType)dye.ItemId] = dye;
    }

    private void PopulateSecretSeeds(List<SecretSeedProperty> secretSeeds)
    {
        SecretSeedByCode.Clear();
        foreach (var seed in secretSeeds)
            SecretSeedByCode[Regex.Replace(seed.Code.ToLower(), "[^a-z0-9]+", "")] = seed;
    }

    /// <summary>
    /// Item IDs for Angler quests, matching Terraria.Main.anglerQuestItemNetIDs (0..38: 2450..2488, 39: 4393, 40: 4394).
    /// </summary>
    private static readonly int[] AnglerQuestItemTypes = [.. Enumerable.Range(2450, 39), 4393, 4394];

    private void PopulateAnglerQuests()
    {
        AnglerQuests.Clear();
        for (int i = 0; i < AnglerQuestItemTypes.Length; i++)
        {
            int itemType = AnglerQuestItemTypes[i];
            ItemByType.TryGetValue((ItemType)itemType, out var item);
            AnglerQuests.Add(new AnglerQuestProperty
            {
                QuestId = i,
                ItemId = itemType,
                Item = item
            });
        }
    }

    // Christmas tree decorations. The tree tile packs all four slots into V:
    // star (bits 0-2), garland (bits 3-5), bulb (bits 6-9) and lights (bits 10-13).
    // Slot value 0 means "none"; the rest map to items by a fixed offset.
    private const int XmasStarItemOffset = 1873;    // V 1..4  → 1874..1877
    private const int XmasGarlandItemOffset = 1877; // V 1..6  → 1878..1883
    private const int XmasBulbItemOffset = 1883;    // V 1..11 → 1884..1894
    private const int XmasLightItemOffset = 1894;   // V 1..11 → 1895..1905

    private void PopulateXmasDecorations()
    {
        PopulateXmasList(XmasStarToppers, XmasStarItemOffset, 4);
        PopulateXmasList(XmasGarlands, XmasGarlandItemOffset, 6);
        PopulateXmasList(XmasBulbs, XmasBulbItemOffset, 11);
        PopulateXmasList(XmasLights, XmasLightItemOffset, 11);

        void PopulateXmasList(List<XmasDecoProperty> list, int itemOffset, int maxValue)
        {
            list.Clear();
            // Value 0 ("none") is supplied by the XAML as a localized placeholder,
            // so the data list only carries real decoration items.
            for (int value = 1; value <= maxValue; value++)
            {
                int itemType = itemOffset + value;
                ItemByType.TryGetValue((ItemType)itemType, out var item);
                list.Add(new XmasDecoProperty
                {
                    Value = value,
                    ItemId = itemType,
                    Item = item
                });
            }
        }
    }

    private void PopulateNpcs(List<NpcData> npcs)
    {
        foreach (var npc in npcs)
            NpcByType[(NpcType)npc.Id] = npc;
    }

    private void PopulateGlobalColors(List<GlobalColorEntry> colors)
    {
        GlobalColors.Clear();
        foreach (var entry in colors)
            GlobalColors[entry.Name] = entry.Color;
    }
}

/// <summary>
/// Axis for texture UV wrapping when tile variants exceed texture dimensions.
/// </summary>
public enum TextureWrapAxis
{
    None,   // No wrapping (default)
    U,      // Wrap on U-axis (horizontal) - most common
    V       // Wrap on V-axis (vertical) - e.g., lamps
}

/// <summary>
/// Rendering pipeline for tree-type tiles that need code-driven texture assembly.
/// </summary>
public enum TreeMode
{
    None,       // Standard frame-based rendering (default)
    Forest,     // Standard trees (tile 5) — tops, branches, trunks
    Palm,       // Palm trees (tile 323) — palm tops, angled trunks
    Gem,        // Gem trees (tiles 583-589) — recolored tree rendering
    Vanity,     // Vanity trees (tiles 596, 616) — custom tree tops
    Ash,        // Ash tree (tile 634) — special ash-style rendering
}

/// <summary>
/// Biome variant for tiles that automatically adapt appearance based on biome.
/// Used for preview rendering with biome dropdown selection.
/// </summary>
internal sealed class BiomeVariant
{
    /// <summary>
    /// Display name for the biome (e.g., "Normal", "Crimson", "Hallowed", "Corrupt").
    /// </summary>
    public string Name { get; set; } = "Default";

    /// <summary>
    /// UV offset to apply to the base frame UV for this biome variant [X, Y].
    /// </summary>
    public Vector2Short UvOffset { get; set; }
}

/// <summary>
/// Configuration for texture UV wrapping when tile variants exceed texture dimensions.
/// The WrapThreshold is computed at runtime from actual texture dimensions.
/// </summary>
internal sealed class TextureWrap
{
    /// <summary>
    /// Which axis to wrap on (U = horizontal, V = vertical).
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public TextureWrapAxis Axis { get; set; } = TextureWrapAxis.None;

    /// <summary>
    /// How much to offset the perpendicular axis per wrap (e.g., 36 pixels).
    /// </summary>
    public short OffsetIncrement { get; set; }

    /// <summary>
    /// Optional: only apply wrapping when V equals this value (e.g., 18 for type 185).
    /// </summary>
    public short? ConditionalV { get; set; }

    /// <summary>
    /// Runtime-computed wrap threshold from texture.Width (U-axis) or texture.Height (V-axis).
    /// Cached after texture loading for performance.
    /// </summary>
    public int WrapThreshold { get; set; }
}

internal sealed class WallData
{
    [JsonPropertyOrder(0)]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public int Id { get; set; } = -1;

    [JsonPropertyOrder(1)]
    public string Name { get; set; } = "UNKNOWN";

    [JsonPropertyOrder(2)]
    public string? Key { get; set; }

    [JsonPropertyOrder(3)]
    public TEditColor Color { get; set; } = TEditColor.Magenta;

    [JsonPropertyOrder(4)]
    public byte LargeFrameType { get; set; } = 0;

    [JsonPropertyOrder(5)]
    public int BlendType { get; set; } = -1;
}

internal sealed class TileData
{
    public override string ToString() => LocalizedName;

    [JsonPropertyOrder(0)]
    public int Id { get; set; }

    [JsonPropertyOrder(1)]
    public string Name { get; set; } = "UNKNOWN";

    private string? _localizedName;

    /// <summary>Localized display name; falls back to <see cref="Name"/>.</summary>
    [JsonIgnore]
    public string LocalizedName
    {
        get => _localizedName ?? Name;
        set => _localizedName = value;
    }

    [JsonPropertyOrder(2)]
    public string? Key { get; set; }

    [JsonPropertyOrder(3)]
    public TEditColor Color { get; set; }

    public Vector2Short TextureGrid { get; set; } = new Vector2Short(16, 16);
    public Vector2Short FrameGap { get; set; } = new Vector2Short(2, 2);

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public FramePlacement Placement { get; set; }

    public bool IsAnimated { get; set; }
    public bool IsLight { get; set; }
    public bool IsSolidTop { get; set; }
    public bool IsSolid { get; set; }
    public bool SaveSlope { get; set; }

    [JsonIgnore]
    public bool HasSlopes => IsSolid || SaveSlope;

    public List<FrameProperty>? Frames { get; set; }
    public Vector2Short[]? FrameSize { get; set; } = [new Vector2Short(1, 1)];

    public bool IsFramed { get; set; }
    public bool IsGrass { get; set; }
    public bool IsPlatform { get; set; }
    public bool IsChest { get; set; }
    public bool IsSign { get; set; }
    [JsonPropertyName("isTileEntity")]
    public bool IsEntity { get; set; }
    public bool StopsWallsFloodFill { get; set; }
    public bool IsCactus { get; set; }
    public bool IsStone { get; set; }
    public bool CanBlend { get; set; }
    public int? MergeWith { get; set; }
    public string? FrameNameSuffix { get; set; }
    public TextureWrap? TextureWrap { get; set; }
    public byte LargeFrameType { get; set; } = 0;

    /// <summary>
    /// Activates code-driven tree rendering pipeline for tree-type tiles.
    /// When set, the preview system uses tree-specific texture assembly (tops, branches, trunks)
    /// instead of standard frame-based preview.
    /// </summary>
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public TreeMode TreeMode { get; set; } = TreeMode.None;

    /// <summary>
    /// Biome variants for tiles that automatically adapt based on biome (e.g., palm trees).
    /// When present, enables biome dropdown in sprite picker for preview selection.
    /// </summary>
    public List<BiomeVariant>? BiomeVariants { get; set; }

    /// <summary>
    /// Half-width and half-height (in tiles) of the buff detection zone centered on this tile.
    /// Null if the tile does not grant a passive buff.
    /// </summary>
    public Vector2Short? BuffRadius { get; set; }

    /// <summary>
    /// Display name of the buff granted by this tile (e.g., "Cozy Fire", "Heart Lamp").
    /// </summary>
    public string? BuffName { get; set; }

    /// <summary>
    /// RGBA overlay color used to render the buff radius visualisation.
    /// </summary>
    public TEditColor? BuffColor { get; set; }
}
