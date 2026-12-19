using System.Collections.Generic;
using System.Linq;
using TEdit.Terraria.DataModel;

namespace TEdit.Terraria;

public sealed partial class Configuration
{
    public MorphSettingsInfo MorphSettings { get; } = new(Data.Morphs);
    public MorphSettingsInfo DestructiveMorphSettings { get; } = new(Data.DestructiveMorphs ?? Data.Morphs);

    public MorphSettingsInfo GetMorphSettings(MorphMode mode) =>
        mode == MorphMode.GenerateBiome ? DestructiveMorphSettings : MorphSettings;
}

public sealed class MorphSettingsInfo
{
    /// <summary>
    /// Column width for moss plant sprites (tile 184). Each moss type occupies one 22px column.
    /// </summary>
    public const short MossPlantColumnWidth = MorphConfiguration.MossPlantColumnWidth;
    public IReadOnlyDictionary<string, MorphBiomeInfo> Biomes { get; }
    public IReadOnlyDictionary<string, int> MossTypes { get; }
    public IReadOnlyList<MorphGroupInfo> MorphGroups { get; }
    private readonly MorphConfiguration _source;

    internal MorphSettingsInfo(MorphConfiguration source)
    {
        _source = source;
        Biomes = source.Biomes.ToDictionary(x => x.Key, x => new MorphBiomeInfo(x.Value)).AsReadOnly();
        MossTypes = source.MossTypes.AsReadOnly();
        MorphGroups = Configuration.Snapshot(source.MorphGroups.Select(x => new MorphGroupInfo(x)));
    }

    public bool IsMoss(ushort type) => _source.IsMoss(type);

    /// <summary>
    /// Get the sprite column index (0-based) for a moss tile type.
    /// Returns -1 if the type is not a known moss.
    /// </summary>
    public int GetMossColumnIndex(int mossTileId) => _source.GetMossColumnIndex(mossTileId);
}

public sealed class MorphBiomeInfo
{
    public string Name { get; }
    public IReadOnlyList<MorphIdInfo> MorphTiles { get; }
    public IReadOnlyList<MorphIdInfo> MorphWalls { get; }

    internal MorphBiomeInfo(MorphBiomeData source)
    {
        Name = source.Name;
        MorphTiles = Configuration.Snapshot(source.MorphTiles.Select(x => new MorphIdInfo(x)));
        MorphWalls = Configuration.Snapshot(source.MorphWalls.Select(x => new MorphIdInfo(x)));
    }
}

public sealed class MorphIdInfo
{
    public string Name { get; }
    public bool Delete { get; }
    public bool UseMoss { get; }
    public MorphIdLevelsInfo Default { get; }
    public MorphIdLevelsInfo? TouchingAir { get; }
    public MorphIdLevelsInfo? Gravity { get; }
    public IReadOnlySet<ushort> SourceIds { get; }
    public IReadOnlyList<MorphSpriteUvOffsetInfo> SpriteOffsets { get; }

    /// <summary>
    /// When set, this MorphId replaces a multi-tile sprite with a different tile type.
    /// Populated by ExpandGroups() — not serialized in JSON.
    /// </summary>
    public MorphSpriteReplacementInfo? SpriteReplacement { get; }

    internal MorphIdInfo(MorphId source)
    {
        Name = source.Name;
        Delete = source.Delete;
        UseMoss = source.UseMoss;
        Default = new(source.Default);
        TouchingAir = source.TouchingAir == null ? null : new(source.TouchingAir);
        Gravity = source.Gravity == null ? null : new(source.Gravity);
        SourceIds = source.SourceIds.AsReadOnly();
        SpriteOffsets = Configuration.Snapshot(source.SpriteOffsets.Select(x => new MorphSpriteUvOffsetInfo(x)));
        SpriteReplacement = source.SpriteReplacement == null ? null : new(source.SpriteReplacement);
    }
}

public sealed class MorphIdLevelsInfo
{
    public ushort? EvilId { get; }
    public ushort? SkyId { get; }
    public ushort? DirtId { get; }
    public ushort? RockId { get; }
    public ushort? DeepRockId { get; }
    public ushort? HellId { get; }

    internal MorphIdLevelsInfo(MorphIdLevels source)
    {
        EvilId = source.EvilId;
        SkyId = source.SkyId;
        DirtId = source.DirtId;
        RockId = source.RockId;
        DeepRockId = source.DeepRockId;
        HellId = source.HellId;
    }

    public ushort? GetId(MorphLevel level, bool useEvil)
    {
        if (useEvil && EvilId != null)
        {
            return EvilId;
        }

        if (level == MorphLevel.Dirt)
        {
            return DirtId ?? SkyId;
        }

        if (level == MorphLevel.Rock)
        {
            return RockId ?? DirtId ?? SkyId;
        }

        if (level == MorphLevel.DeepRock)
        {
            return DeepRockId ?? RockId ?? DirtId ?? SkyId;
        }

        if (level == MorphLevel.Hell)
        {
            return HellId ?? DeepRockId ?? RockId ?? DirtId ?? SkyId;
        }

        // default to sky
        return SkyId;
    }
}

/// <summary>
/// Flags a MorphId as a cross-tile-ID multi-tile sprite replacement.
/// At morph time, source and target SpriteItems are resolved from WorldConfiguration.Sprites2.
/// Populated by MorphConfiguration.ExpandGroups() — not serialized.
/// </summary>
public sealed class MorphSpriteReplacementInfo
{
    public ushort TargetTileId { get; }

    internal MorphSpriteReplacementInfo(MorphSpriteReplacement source)
    {
        TargetTileId = source.TargetTileId;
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
    public ushort? TileId { get; }
    public short? FrameU { get; }
    public short? FrameV { get; }
    public short? FrameWidth { get; }
    public short? FrameHeight { get; }
    public bool Delete { get; }

    internal MorphGroupVariantInfo(MorphGroupVariant source)
    {
        TileId = source.TileId;
        FrameU = source.FrameU;
        FrameV = source.FrameV;
        FrameWidth = source.FrameWidth;
        FrameHeight = source.FrameHeight;
        Delete = source.Delete;
    }
}
