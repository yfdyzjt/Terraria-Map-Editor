using System.Collections.Immutable;

namespace TEdit.Refactor.Terraria.DataModel;

/// <summary>
/// Controls whether morphing performs conservative biome conversion or broad biome generation.
/// </summary>
public enum MorphMode
{
    SafeConvert,
    GenerateBiome
}

public enum MorphLevel
{
    Sky,
    Dirt,
    Rock,
    DeepRock,
    Hell
}

public sealed class MorphBiomeData
{
    /// <summary>
    /// Column width for moss plant sprites (tile 184). Each moss type occupies one 22px column.
    /// </summary>
    public const short MossPlantColumnWidth = 22;

    public string Name { get; init; } = string.Empty;
    public ImmutableArray<MorphIdData<TileType>> MorphTiles { get; init; } = [];
    public ImmutableArray<MorphIdData<WallType>> MorphWalls { get; init; } = [];
}

public sealed class MorphIdData<T> where T : struct, Enum
{
    public string Name { get; init; } = string.Empty;
    public bool Delete { get; init; }
    public bool UseMoss { get; init; }

    public MorphIdLevelsData<T> Default { get; init; } = new();
    public MorphIdLevelsData<T>? TouchingAir { get; init; }
    public MorphIdLevelsData<T>? Gravity { get; init; }

    public ImmutableHashSet<T> SourceIds { get; init; } = [];
    public ImmutableArray<MorphSpriteUVOffsetData> SpriteOffsets { get; init; } = [];

    /// <summary>
    /// When set, this MorphId replaces a multi-tile sprite with a different tile type.
    /// Populated by ExpandGroups() — not serialized in JSON.
    /// </summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public MorphSpriteReplacementData? SpriteReplacement { get; init; }
}

public sealed class MorphIdLevelsData<T> where T : struct, Enum
{
    public T? EvilId { get; init; }
    public T? SkyId { get; init; }
    public T? DirtId { get; init; }
    public T? RockId { get; init; }
    public T? DeepRockId { get; init; }
    public T? HellId { get; init; }
}

/// <summary>
/// Flags a MorphId as a cross-tile-ID multi-tile sprite replacement.
/// At morph time, source and target SpriteItems are resolved from WorldConfiguration.Sprites2.
/// Populated by MorphConfiguration.ExpandGroups() — not serialized.
/// </summary>
public sealed class MorphSpriteReplacementData
{
    public TileType TargetTileId { get; init; }
}

public sealed class MorphSpriteUVOffsetData
{
    public short MinU { get; init; }
    public short MaxU { get; init; }
    public short OffsetU { get; init; }
    public short MinV { get; init; }
    public short MaxV { get; init; }
    public short OffsetV { get; init; }
    public bool UseFilterV { get; init; }
    public bool Delete { get; init; }
}
