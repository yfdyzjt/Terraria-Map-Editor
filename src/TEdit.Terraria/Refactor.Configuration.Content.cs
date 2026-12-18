#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using TEdit.Common;
using TEdit.Geometry;
using TEdit.Terraria.DataModel;
using TEdit.Terraria.Objects;

namespace TEdit.Terraria;

public enum ContentKind { Tile, Wall, Item, Npc, Prefix, Paint, Dye }

public abstract record ContentDefinition(int Id, string? Key, string Name)
{
    public bool IsMod { get; internal init; }
}

public sealed record ContentInfo(ContentKind Kind, int Id, string? Key, string LocalizedName);
public sealed record BiomeVariantInfo(string Name, Vector2Short UvOffset);
public sealed record TextureWrapInfo(TextureWrapAxis Axis, short OffsetIncrement, short? ConditionalV, int WrapThreshold);

public sealed partial record TileInfo : ContentDefinition
{
    public TEditColor Color { get; }
    public Vector2Short TextureGrid { get; internal init; }
    public Vector2Short FrameGap { get; internal init; }
    public FramePlacement Placement { get; }
    public bool IsAnimated { get; internal init; }
    public bool IsLight { get; }
    public bool IsSolidTop { get; }
    public bool IsSolid { get; }
    public bool SaveSlope { get; }
    public IReadOnlyList<FrameInfo>? Frames { get; internal init; }
    public IReadOnlyList<Vector2Short>? FrameSize { get; internal init; }
    public bool IsFramed { get; }
    public bool IsGrass { get; }
    public bool IsPlatform { get; }
    public bool IsCactus { get; }
    public bool IsStone { get; }
    public bool CanBlend { get; }
    public int? MergeWith { get; }
    public string? FrameNameSuffix { get; }
    public TextureWrapInfo? TextureWrap { get; }
    public byte LargeFrameType { get; }
    public TreeMode TreeMode { get; internal init; }
    public IReadOnlyList<BiomeVariantInfo>? BiomeVariants { get; }
    public Vector2Short? BuffRadius { get; }
    public string? BuffName { get; }
    public TEditColor? BuffColor { get; }
    public static TileInfo Air { get; } = new(new TileData { Id = -1, Name = "Air", Color = TEditColor.Transparent });
    public bool HasSlopes => IsSolid || SaveSlope;
    public string ModName => Name.Contains(':') ? Name[..Name.IndexOf(':')] : string.Empty;
    public string ShortName => Name.Contains(':') ? Name[(Name.IndexOf(':') + 1)..] : Name;

    internal TileInfo(TileData source) : base(source.Id, source.Key, source.Name)
    {
        Color = source.Color;
        TextureGrid = source.TextureGrid;
        FrameGap = source.FrameGap;
        Placement = source.Placement;
        IsAnimated = source.IsAnimated;
        IsLight = source.IsLight;
        IsSolidTop = source.IsSolidTop;
        IsSolid = source.IsSolid;
        SaveSlope = source.SaveSlope;
        Frames = source.Frames?.Select((f, i) => new FrameInfo(f, i)).ToList().AsReadOnly();
        FrameSize = source.FrameSize is null ? null : Array.AsReadOnly(source.FrameSize);
        IsFramed = source.IsFramed;
        IsGrass = source.IsGrass;
        IsPlatform = source.IsPlatform;
        IsCactus = source.IsCactus;
        IsStone = source.IsStone;
        CanBlend = source.CanBlend;
        MergeWith = source.MergeWith;
        FrameNameSuffix = source.FrameNameSuffix;
        TextureWrap = source.TextureWrap is { } w ? new(w.Axis, w.OffsetIncrement, w.ConditionalV, w.WrapThreshold) : null;
        LargeFrameType = source.LargeFrameType;
        TreeMode = source.TreeMode;
        BiomeVariants = source.BiomeVariants?.Select(v => new BiomeVariantInfo(v.Name, v.UvOffset)).ToList().AsReadOnly();
        BuffRadius = source.BuffRadius;
        BuffName = source.BuffName;
        BuffColor = source.BuffColor;
    }
}

public sealed record WallInfo : ContentDefinition
{
    public TEditColor Color { get; }
    public byte LargeFrameType { get; }
    public int BlendType { get; }
    public string ModName => Name.Contains(':') ? Name[..Name.IndexOf(':')] : string.Empty;
    public string ShortName => Name.Contains(':') ? Name[(Name.IndexOf(':') + 1)..] : Name;

    internal WallInfo(WallProperty source) : base(source.Id, source.Key, source.Name)
    {
        Color = source.Color;
        LargeFrameType = source.LargeFrameType;
        BlendType = source.BlendType;
    }
}

public sealed record ItemInfo : ContentDefinition
{
    public float Scale { get; }
    public int MaxStackSize { get; }
    public bool IsFood { get; }
    public bool IsKite { get; }
    public bool IsCritter { get; }
    public bool IsAccessory { get; }
    public bool IsRackable { get; }
    public bool IsMount { get; }
    public int? Head { get; }
    public int? Body { get; }
    public int? Legs { get; }
    public bool? DrawFullHair { get; }
    public bool? DrawHatHair { get; }
    public int? WingSlot { get; }
    public int? BackSlot { get; }
    public int? BalloonSlot { get; }
    public int? ShoeSlot { get; }
    public int? WaistSlot { get; }
    public int? NeckSlot { get; }
    public int? FaceSlot { get; }
    public int? ShieldSlot { get; }
    public int? HandOnSlot { get; }
    public int? HandOffSlot { get; }
    public int? FrontSlot { get; }
    public int? CreateTile { get; }
    public int? CreateWall { get; }
    public int? TextureId { get; }
    public int Tally { get; }
    public string Rarity { get; }
    public TEditColor RarityColor { get; }
    public Vector2Short UV { get; }
    public Vector2Short Size { get; }
    public TEditColor Color => TEditColor.Transparent;

    internal ItemInfo(ItemProperty source) : base(source.Id, source.Key, source.Name)
    {
        Scale = source.Scale;
        MaxStackSize = source.MaxStackSize;
        IsFood = source.IsFood;
        IsKite = source.IsKite;
        IsCritter = source.IsCritter;
        IsAccessory = source.IsAccessory;
        IsRackable = source.IsRackable;
        IsMount = source.IsMount;
        Head = source.Head;
        Body = source.Body;
        Legs = source.Legs;
        DrawFullHair = source.DrawFullHair;
        DrawHatHair = source.DrawHatHair;
        WingSlot = source.WingSlot;
        BackSlot = source.BackSlot;
        BalloonSlot = source.BalloonSlot;
        ShoeSlot = source.ShoeSlot;
        WaistSlot = source.WaistSlot;
        NeckSlot = source.NeckSlot;
        FaceSlot = source.FaceSlot;
        ShieldSlot = source.ShieldSlot;
        HandOnSlot = source.HandOnSlot;
        HandOffSlot = source.HandOffSlot;
        FrontSlot = source.FrontSlot;
        CreateTile = source.CreateTile;
        CreateWall = source.CreateWall;
        TextureId = source.TextureId;
        Tally = source.Tally;
        Rarity = source.Rarity;
        RarityColor = source.RarityColor;
        UV = source.UV;
        Size = source.Size;
    }
}

public sealed record NpcInfo : ContentDefinition
{
    public RectangleInt32 SourceRect { get; }
    public int TileOffsetY { get; }
    public IReadOnlyList<string>? Variants { get; }
    public bool CanShimmer { get; }

    internal NpcInfo(NpcData source) : base(source.Id, source.Key, source.Name)
    {
        SourceRect = source.SourceRect;
        TileOffsetY = source.TileOffsetY;
        Variants = source.Variants?.AsReadOnly();
        CanShimmer = source.CanShimmer;
    }
}

public sealed record PrefixInfo(int Id, string? Key, string Name) : ContentDefinition(Id, Key, Name)
{
    internal PrefixInfo(PrefixData value) : this(value.Id, value.Key, value.Name) { }
}

public sealed record PaintInfo(int Id, string? Key, string Name, TEditColor Color) : ContentDefinition(Id, Key, Name)
{
    internal PaintInfo(PaintProperty value) : this(value.Id, value.Key, value.Name, value.Color) { }
}

public sealed record DyeInfo(int Id, string? Key, string Name, TEditColor Color) : ContentDefinition(Id, Key, Name)
{
    internal DyeInfo(DyeProperty value, string? key) : this(value.ItemId, key, value.Name, value.Color) { }
}

public sealed partial class Configuration
{
    private readonly Dictionary<string, int> _npcIds;
    private Dictionary<int, TileInfo> _tileById;
    private readonly Dictionary<int, WallInfo> _wallById;
    private readonly Dictionary<int, ItemInfo> _itemById;
    private readonly Dictionary<int, NpcInfo> _npcById;
    private readonly Dictionary<int, PrefixInfo> _prefixById;
    private readonly Dictionary<int, PaintInfo> _paintById;
    private readonly Dictionary<int, DyeInfo> _dyeById;

    public IReadOnlyList<TileInfo> Tiles { get; private set; }
    public IReadOnlyList<WallInfo> Walls { get; }
    public IReadOnlyList<ItemInfo> Items { get; }
    public IReadOnlyList<NpcInfo> Npcs { get; }
    public IReadOnlyList<PrefixInfo> Prefixes { get; }
    public IReadOnlyList<PaintInfo> Paints { get; }
    public IReadOnlyList<DyeInfo> Dyes { get; }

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
}
