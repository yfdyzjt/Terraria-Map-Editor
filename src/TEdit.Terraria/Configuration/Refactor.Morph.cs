using System;
using System.Collections.Generic;
using System.Linq;
using TEdit.Terraria.DataModel;

namespace TEdit.Terraria;

public sealed class MorphSettingsInfo
{
    /// <summary>
    /// Column width for moss plant sprites (tile 184). Each moss type occupies one 22px column.
    /// </summary>
    public const short MossPlantColumnWidth = MorphConfiguration.MossPlantColumnWidth;
    public IReadOnlyDictionary<string, MorphBiomeInfo> Biomes { get; }
    public IReadOnlyDictionary<string, TileType> MossTypes { get; }
    public IReadOnlyList<MorphGroupInfo> MorphGroups { get; }
    private readonly MorphConfiguration _source;

    internal MorphSettingsInfo(MorphConfiguration source)
    {
        _source = source;
        Biomes = source.Biomes.ToDictionary(x => x.Key, x => new MorphBiomeInfo(x.Value)).AsReadOnly();
        MossTypes = source.MossTypes.ToDictionary(x => x.Key, x => checked((TileType)x.Value)).AsReadOnly();
        MorphGroups = Configuration.Snapshot(source.MorphGroups.Select(x => new MorphGroupInfo(x)));
    }

    public bool IsMoss(TileType type) => _source.IsMoss((ushort)type);

    /// <summary>
    /// Get the sprite column index (0-based) for a moss tile type.
    /// Returns -1 if the type is not a known moss.
    /// </summary>
    public int GetMossColumnIndex(TileType mossTileType) => _source.GetMossColumnIndex((int)mossTileType);
}

public sealed class MorphBiomeInfo
{
    public string Name { get; }
    public IReadOnlyList<MorphTypeInfo<TileType>> MorphTiles { get; }
    public IReadOnlyList<MorphTypeInfo<WallType>> MorphWalls { get; }

    internal MorphBiomeInfo(MorphBiomeData source)
    {
        Name = source.Name;
        MorphTiles = Configuration.Snapshot(source.MorphTiles.Select(x => new MorphTypeInfo<TileType>(x, static type => (TileType)type)));
        MorphWalls = Configuration.Snapshot(source.MorphWalls.Select(x => new MorphTypeInfo<WallType>(x, static type => (WallType)type)));
    }
}

public sealed class MorphTypeInfo<T> where T : struct, Enum
{
    public string Name { get; }
    public bool Delete { get; }
    public bool UseMoss { get; }
    public MorphTypeLevelsInfo<T> Default { get; }
    public MorphTypeLevelsInfo<T>? TouchingAir { get; }
    public MorphTypeLevelsInfo<T>? Gravity { get; }
    public IReadOnlySet<T> SourceTypes { get; }
    public IReadOnlyList<MorphSpriteUvOffsetInfo> SpriteOffsets { get; }

    /// <summary>
    /// When set, this MorphId replaces a multi-tile sprite with a different tile type.
    /// Populated by ExpandGroups() — not serialized in JSON.
    /// </summary>
    public MorphSpriteReplacementInfo? SpriteReplacement { get; }

    internal MorphTypeInfo(MorphId source, Func<ushort, T> convert)
    {
        Name = source.Name;
        Delete = source.Delete;
        UseMoss = source.UseMoss;
        Default = new(source.Default, convert);
        TouchingAir = source.TouchingAir == null ? null : new(source.TouchingAir, convert);
        Gravity = source.Gravity == null ? null : new(source.Gravity, convert);
        SourceTypes = source.SourceIds.Select(convert).ToHashSet().AsReadOnly();
        SpriteOffsets = Configuration.Snapshot(source.SpriteOffsets.Select(x => new MorphSpriteUvOffsetInfo(x)));
        SpriteReplacement = source.SpriteReplacement == null ? null : new(source.SpriteReplacement);
    }
}

public sealed class MorphTypeLevelsInfo<T> where T : struct, Enum
{
    public T? EvilType { get; }
    public T? SkyType { get; }
    public T? DirtType { get; }
    public T? RockType { get; }
    public T? DeepRockType { get; }
    public T? HellType { get; }

    internal MorphTypeLevelsInfo(MorphIdLevels source, Func<ushort, T> convert)
    {
        EvilType = source.EvilId.HasValue ? convert(source.EvilId.Value) : null;
        SkyType = source.SkyId.HasValue ? convert(source.SkyId.Value) : null;
        DirtType = source.DirtId.HasValue ? convert(source.DirtId.Value) : null;
        RockType = source.RockId.HasValue ? convert(source.RockId.Value) : null;
        DeepRockType = source.DeepRockId.HasValue ? convert(source.DeepRockId.Value) : null;
        HellType = source.HellId.HasValue ? convert(source.HellId.Value) : null;
    }

    public T? GetTargetType(MorphLevel level, bool useEvil)
    {
        if (useEvil && EvilType != null)
        {
            return EvilType;
        }

        if (level == MorphLevel.Dirt)
        {
            return DirtType ?? SkyType;
        }

        if (level == MorphLevel.Rock)
        {
            return RockType ?? DirtType ?? SkyType;
        }

        if (level == MorphLevel.DeepRock)
        {
            return DeepRockType ?? RockType ?? DirtType ?? SkyType;
        }

        if (level == MorphLevel.Hell)
        {
            return HellType ?? DeepRockType ?? RockType ?? DirtType ?? SkyType;
        }

        // default to sky
        return SkyType;
    }
}

/// <summary>
/// Flags a MorphId as a cross-tile-ID multi-tile sprite replacement.
/// At morph time, source and target SpriteItems are resolved from WorldConfiguration.Sprites2.
/// Populated by MorphConfiguration.ExpandGroups() — not serialized.
/// </summary>
public sealed class MorphSpriteReplacementInfo
{
    public TileType TargetTileType { get; }

    internal MorphSpriteReplacementInfo(MorphSpriteReplacement source)
    {
        TargetTileType = (TileType)source.TargetTileId;
    }
}

public sealed class MorphSpriteUvOffsetInfo
{
    public short MinU { get; }
    public short MaxU { get; }
    public short OffsetU { get; }
    public short MinV { get; }
    public short MaxV { get; }
    public short OffsetV { get; }
    public bool UseFilterV { get; }
    public bool Delete { get; }

    internal MorphSpriteUvOffsetInfo(MorphSpriteUVOffset source)
    {
        MinU = source.MinU;
        MaxU = source.MaxU;
        OffsetU = source.OffsetU;
        MinV = source.MinV;
        MaxV = source.MaxV;
        OffsetV = source.OffsetV;
        UseFilterV = source.UseFilterV;
        Delete = source.Delete;
    }
}

public sealed class MorphGroupInfo
{
    public string Name { get; }
    public string Category { get; }
    public IReadOnlyDictionary<string, MorphGroupVariantInfo> Variants { get; }

    internal MorphGroupInfo(MorphGroup source)
    {
        Name = source.Name;
        Category = source.Category;
        Variants = source.Variants.ToDictionary(x => x.Key, x => new MorphGroupVariantInfo(x.Value)).AsReadOnly();
    }
}

public sealed class MorphGroupVariantInfo
{
    public TileType? TileType { get; }
    public short? FrameU { get; }
    public short? FrameV { get; }
    public short? FrameWidth { get; }
    public short? FrameHeight { get; }
    public bool Delete { get; }

    internal MorphGroupVariantInfo(MorphGroupVariant source)
    {
        TileType = (TileType?)source.TileId;
        FrameU = source.FrameU;
        FrameV = source.FrameV;
        FrameWidth = source.FrameWidth;
        FrameHeight = source.FrameHeight;
        Delete = source.Delete;
    }
}
