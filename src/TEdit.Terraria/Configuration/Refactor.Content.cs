using System;
using System.Collections.Generic;
using System.Linq;
using TEdit.Common;
using TEdit.Geometry;
using TEdit.Terraria.DataModel;
using TEdit.Terraria.Objects;

namespace TEdit.Terraria;

public enum ContentKind { Tile, Wall, Item, Npc, Prefix, Paint, Dye }

public abstract record ContentDefinition(string? Key, string Name)
{
    public abstract ContentKind Kind { get; }
    public abstract int Id { get; }
}

public sealed record ContentInfo(ContentKind Kind, int Id, string? Key, string LocalizedName);

/// <summary>
/// Biome variant for tiles that automatically adapt appearance based on biome.
/// Used for preview rendering with biome dropdown selection.
/// </summary>
public sealed record BiomeVariantInfo(string Name, Vector2Short UvOffset);

/// <summary>
/// Configuration for texture UV wrapping when tile variants exceed texture dimensions.
/// The WrapThreshold is computed at runtime from actual texture dimensions.
/// </summary>
public sealed record TextureWrapInfo(TextureWrapAxis Axis, short OffsetIncrement, short? ConditionalV, int WrapThreshold);

public sealed record TileInfo : ContentDefinition
{
    public TileType? Type { get; }
    public override ContentKind Kind => ContentKind.Tile;
    public override int Id => (int?)Type ?? -1;
    public TEditColor Color { get; }
    public Vector2Short TextureGrid { get; }
    public Vector2Short FrameGap { get; }
    public FramePlacement Placement { get; }
    public bool IsAnimated { get; }
    public bool IsLight { get; }
    public bool IsSolidTop { get; }
    public bool IsSolid { get; }
    public bool SaveSlope { get; }
    public IReadOnlyList<FrameInfo>? Frames { get; internal init; }
    public IReadOnlyList<Vector2Short>? FrameSize { get; }
    public bool IsFramed { get; }
    public bool IsGrass { get; }
    public bool IsPlatform { get; }
    public bool IsChest { get; }
    public bool IsSign { get; }
    public bool IsTileEntity { get; }
    public bool StopsWallsFloodFill { get; }
    public bool IsCactus { get; }
    public bool IsStone { get; }
    public bool CanBlend { get; }
    public TileType? MergeWith { get; }
    public bool MergeWithAll { get; }
    public string? FrameNameSuffix { get; }
    public TextureWrapInfo? TextureWrap { get; }
    public byte LargeFrameType { get; }

    /// <summary>
    /// Activates code-driven tree rendering pipeline for tree-type tiles.
    /// When set, the preview system uses tree-specific texture assembly (tops, branches, trunks)
    /// instead of standard frame-based preview.
    /// </summary>
    public TreeMode TreeMode { get; }

    /// <summary>
    /// Biome variants for tiles that automatically adapt based on biome (e.g., palm trees).
    /// When present, enables biome dropdown in sprite picker for preview selection.
    /// </summary>
    public IReadOnlyList<BiomeVariantInfo>? BiomeVariants { get; }

    /// <summary>
    /// Half-width and half-height (in tiles) of the buff detection zone centered on this tile.
    /// Null if the tile does not grant a passive buff.
    /// </summary>
    public Vector2Short? BuffRadius { get; }

    /// <summary>
    /// Display name of the buff granted by this tile (e.g., "Cozy Fire", "Heart Lamp").
    /// </summary>
    public string? BuffName { get; }

    /// <summary>
    /// RGBA overlay color used to render the buff radius visualisation.
    /// </summary>
    public TEditColor? BuffColor { get; }

    // Add air brick first
    public static TileInfo Air { get; } = new(new TileData { Id = -1, Name = "Air", Color = TEditColor.Transparent });
    public bool HasSlopes => IsSolid || SaveSlope;

    internal TileInfo(TileData source) : base(source.Key, source.Name)
    {
        Type = source.Id == -1 ? null : checked((TileType)source.Id);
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
        IsChest = source.IsChest;
        IsSign = source.IsSign;
        IsTileEntity = source.IsTileEntity;
        StopsWallsFloodFill = source.StopsWallsFloodFill;
        IsCactus = source.IsCactus;
        IsStone = source.IsStone;
        CanBlend = source.CanBlend;
        MergeWithAll = source.MergeWith == -1;
        MergeWith = MergeWithAll ? null : checked((TileType?)source.MergeWith);
        FrameNameSuffix = source.FrameNameSuffix;
        TextureWrap = source.TextureWrap is { } w ? new(w.Axis, w.OffsetIncrement, w.ConditionalV, w.WrapThreshold) : null;
        LargeFrameType = source.LargeFrameType;
        TreeMode = source.TreeMode;
        BiomeVariants = source.BiomeVariants?.Select(v => new BiomeVariantInfo(v.Name, v.UvOffset)).ToList().AsReadOnly();
        BuffRadius = source.BuffRadius;
        BuffName = source.BuffName;
        BuffColor = source.BuffColor;
    }

    internal (int Right, int Bottom) Bounds(FrameInfo frame)
    {
        var size = frame.Size.X > 0 && frame.Size.Y > 0 ? frame.Size : GetFrameSize(frame.UV.Y);
        return (frame.UV.X + (TextureGrid.X + FrameGap.X) * size.X,
                frame.UV.Y + (TextureGrid.Y + FrameGap.Y) * size.Y);
    }

    public int GetFrameSizeIndex(short v)
    {
        if (FrameSize == null || FrameSize.Count <= 1)
            return 0;

        int row = v / TextureGrid.Y;
        int rowTest = 0;

        for (int pos = 0; pos < FrameSize.Count; pos++)
        {
            if (row == rowTest)
            {
                return pos;
            }

            rowTest += FrameSize[pos].Y;
        }
        return FrameSize.Count - 1;
    }

    public Vector2Short GetFrameSize(short v) => FrameSize?[GetFrameSizeIndex(v)] ?? new Vector2Short(1, 1);

    public bool IsOrigin(Vector2Short uv)
    {
        if (uv == Vector2Short.Zero) return true;
        if (FrameSize == null) return false;

        var renderUV = GetRenderUV(uv.X, uv.Y);
        var frameSizeIx = GetFrameSizeIndex((short)renderUV.Y);
        var frameSize = FrameSize[frameSizeIx];

        if (frameSizeIx == 0)
        {
            return (renderUV.X % ((TextureGrid.X + FrameGap.X) * frameSize.X) == 0 &&
                    renderUV.Y % ((TextureGrid.Y + FrameGap.Y) * frameSize.Y) == 0);
        }
        else
        {
            int y = 0;
            for (int i = 0; i < frameSizeIx; i++)
            {
                y += FrameSize[i].Y * (TextureGrid.Y + FrameGap.Y);
            }
            return (renderUV.X % ((TextureGrid.X + FrameGap.X) * frameSize.X) == 0 && renderUV.Y == y);
        }
    }


    public bool IsOrigin(Vector2Short uv, out FrameInfo? frame)
    {
        frame = Frames?.FirstOrDefault(f => f.UV == uv);

        return frame != null;
    }

    public Vector2Short GetWorldUV(ushort U, ushort V)
    {
        int worldU = U;
        int worldV = V;

        var wrap = TextureWrap;

        if (wrap != null && wrap.Axis != TextureWrapAxis.None && wrap.WrapThreshold > 0)
        {
            if (wrap.Axis == TextureWrapAxis.U)
            {
                // For conditional wraps, check against wrapped V value
                if (wrap.ConditionalV.HasValue)
                {
                    int wrapCount = (V - wrap.ConditionalV.Value) / wrap.OffsetIncrement;
                    if (wrapCount > 0)
                    {
                        worldU += wrap.WrapThreshold * wrapCount;
                        worldV -= wrap.OffsetIncrement * wrapCount;
                    }
                }
                else
                {
                    int wrapCount = V / wrap.OffsetIncrement;
                    worldU += wrap.WrapThreshold * wrapCount;
                    worldV -= wrap.OffsetIncrement * wrapCount;
                }
            }
            else // TextureWrapAxis.V
            {
                int wrapCount = U / wrap.OffsetIncrement;
                worldU -= wrap.OffsetIncrement * wrapCount;
                worldV += wrap.WrapThreshold * wrapCount;
            }
        }

        return new Vector2Short((short)worldU, (short)worldV);
    }


    public Vector2Short GetRenderUV(short U, short V)
    {
        int renderU = U;
        int renderV = V;

        var wrap = TextureWrap;

        if (wrap != null && wrap.Axis != TextureWrapAxis.None && wrap.WrapThreshold > 0)
        {
            // Check conditional constraint (e.g., type 185 only when V == 18)
            if (wrap.ConditionalV.HasValue && V != wrap.ConditionalV.Value)
                return new Vector2Short((short)renderU, (short)renderV);

            if (wrap.Axis == TextureWrapAxis.U)
            {
                int wrapCount = U / wrap.WrapThreshold;
                renderU -= wrap.WrapThreshold * wrapCount;
                renderV += wrap.OffsetIncrement * wrapCount;
            }
            else // TextureWrapAxis.V
            {
                int wrapCount = V / wrap.WrapThreshold;
                renderU += wrap.OffsetIncrement * wrapCount;
                renderV -= wrap.WrapThreshold * wrapCount;
            }
        }

        return new Vector2Short((short)renderU, (short)renderV);
    }
}

public sealed record WallInfo : ContentDefinition
{
    public WallType Type { get; }
    public override ContentKind Kind => ContentKind.Wall;
    public override int Id => (int)Type;
    public TEditColor Color { get; }
    public byte LargeFrameType { get; }
    public WallType? BlendType { get; }

    internal WallInfo(WallData source) : base(source.Key, source.Name)
    {
        Type = checked((WallType)source.Id);
        Color = source.Color;
        LargeFrameType = source.LargeFrameType;
        BlendType = source.BlendType == -1 ? null : checked((WallType)source.BlendType);
    }
}

public sealed record ItemInfo : ContentDefinition
{
    public ItemType Type { get; }
    public override ContentKind Kind => ContentKind.Item;
    public override int Id => (int)Type;
    public float Scale { get; }
    public int MaxStackSize { get; }

    // Category flags
    public bool IsFood { get; }
    public bool IsKite { get; }
    public bool IsCritter { get; }
    public bool IsAccessory { get; }
    public bool IsRackable { get; }
    public bool IsMount { get; }

    // Armor slot indexes (null = not an armor piece)
    public int? Head { get; }
    public int? Body { get; }
    public int? Legs { get; }

    // Head armor hair visibility flags (from ArmorIDs.Head.Sets)
    // null = not a head item. When both are false/null, helmet fully covers hair.
    public bool? DrawFullHair { get; }
    public bool? DrawHatHair { get; }

    // Accessory slot indexes (null = not this accessory type)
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

    // Tile/wall placement: which tile or wall this item places (null = none)
    public TileType? CreateTile { get; }
    public WallType? CreateWall { get; }

    // Texture alias: when set, use Item_{TextureId}.xnb instead of Item_{Id}.xnb
    // From ItemID.Sets.TextureCopyLoad — trapped chests, etc.
    public ItemType? TextureType { get; }

    // Kill tally index (0 = none)
    public BannerType Tally { get; }

    // Item rarity name (Master, Expert, Quest, Gray, White, Blue, Green, etc.)
    public string Rarity { get; }

    // Resolved rarity color (set after data load from GlobalColors)
    public TEditColor RarityColor { get; }

    // Legacy properties (for compatibility)
    public Vector2Short UV { get; }
    public Vector2Short Size { get; }
    public TEditColor Color => TEditColor.Transparent;

    internal ItemInfo(ItemProperty source) : base(source.Key, source.Name)
    {
        Type = checked((ItemType)source.Id);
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
        CreateTile = checked((TileType?)source.CreateTile);
        CreateWall = checked((WallType?)source.CreateWall);
        TextureType = (ItemType?)source.TextureId;
        Tally = (BannerType)source.Tally;
        Rarity = source.Rarity;
        RarityColor = source.RarityColor;
        UV = source.UV;
        Size = source.Size;
    }
}

public sealed record NpcInfo : ContentDefinition
{
    public NpcType Type { get; }
    public override ContentKind Kind => ContentKind.Npc;
    public override int Id => (int)Type;
    /// <summary>
    /// Source rectangle for the first frame of the NPC sprite sheet.
    /// Format: [x, y, width, height]. If not specified, uses full texture.
    /// </summary>
    public RectangleInt32 SourceRect { get; }

    /// <summary>
    /// Vertical tile offset for positioning. Positive moves down, negative moves up.
    /// </summary>
    public int TileOffsetY { get; }

    /// <summary>
    /// Ordered list of variant display names (index matches TownNpcVariationIndex).
    /// Null if the NPC has no variants.
    /// </summary>
    public IReadOnlyList<string>? Variants { get; }

    /// <summary>
    /// Whether this NPC supports shimmer transformation.
    /// </summary>
    public bool CanShimmer { get; }

    internal NpcInfo(NpcData source) : base(source.Key, source.Name)
    {
        Type = checked((NpcType)source.Id);
        SourceRect = source.SourceRect;
        TileOffsetY = source.TileOffsetY;
        Variants = source.Variants?.AsReadOnly();
        CanShimmer = source.CanShimmer;
    }
}

public sealed record PrefixInfo(PrefixType Type, string? Key, string Name) : ContentDefinition(Key, Name)
{
    public override ContentKind Kind => ContentKind.Prefix;
    public override int Id => (int)Type;

    internal PrefixInfo(PrefixData value) : this(checked((PrefixType)value.Id), value.Key, value.Name) { }
}

public sealed record PaintInfo(PaintType Type, string? Key, string Name, TEditColor Color) : ContentDefinition(Key, Name)
{
    public override ContentKind Kind => ContentKind.Paint;
    public override int Id => (int)Type;

    internal PaintInfo(PaintProperty value) : this(checked((PaintType)value.Id), value.Key, value.Name, value.Color) { }
}

public sealed record DyeInfo(ItemType Type, string? Key, string Name, TEditColor Color) : ContentDefinition(Key, Name)
{
    public override ContentKind Kind => ContentKind.Dye;
    public override int Id => (int)Type;

    internal DyeInfo(DyeProperty value, string? key) : this(checked((ItemType)value.ItemId), key, value.Name, value.Color) { }
}
