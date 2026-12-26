using System.Collections.Immutable;
using TEdit.Common;
using TEdit.Geometry;

namespace TEdit.Refactor.Terraria.DataModel;

public sealed class TileData
{
    public TileType Id { get; init; }
    public string Name { get; init; } = "UNKNOWN";
    public string? Key { get; init; }
    public TEditColor Color { get; init; }

    public Vector2Short TextureGrid { get; init; } = new Vector2Short(16, 16);
    public Vector2Short FrameGap { get; init; } = new Vector2Short(2, 2);

    public FramePlacement Placement { get; init; }

    public bool IsAnimated { get; init; }
    public bool IsLight { get; init; }
    public bool IsSolidTop { get; init; }
    public bool IsSolid { get; init; }
    public bool SaveSlope { get; init; }

    public ImmutableArray<FrameData>? Frames { get; init; }
    public ImmutableArray<Vector2Short>? FrameSize { get; init; } = [new Vector2Short(1, 1)];

    public string? Special { get; init; }
    public bool IsFramed { get; init; }
    public bool IsGrass { get; init; }
    public bool IsPlatform { get; init; }
    public bool IsChest { get; init; }
    public bool IsSign { get; init; }
    public bool IsTileEntity { get; init; }
    public bool StopsWallsFloodFill { get; init; }
    public bool IsCactus { get; init; }
    public bool IsStone { get; init; }
    public bool CanBlend { get; init; }
    public int? MergeWith { get; init; }
    public string? FrameNameSuffix { get; init; }
    public TextureWrapData? TextureWrap { get; init; }
    public byte LargeFrameType { get; init; } = 0;

    /// <summary>
    /// Activates code-driven tree rendering pipeline for tree-type tiles.
    /// When set, the preview system uses tree-specific texture assembly (tops, branches, trunks)
    /// instead of standard frame-based preview.
    /// </summary>
    public TreeMode TreeMode { get; init; } = TreeMode.None;

    /// <summary>
    /// Biome variants for tiles that automatically adapt based on biome (e.g., palm trees).
    /// When present, enables biome dropdown in sprite picker for preview selection.
    /// </summary>
    public ImmutableArray<BiomeVariantData>? BiomeVariants { get; init; }

    /// <summary>
    /// Half-width and half-height (in tiles) of the buff detection zone centered on this tile.
    /// Null if the tile does not grant a passive buff.
    /// </summary>
    public Vector2Short? BuffRadius { get; init; }

    /// <summary>
    /// Display name of the buff granted by this tile (e.g., "Cozy Fire", "Heart Lamp").
    /// </summary>
    public string? BuffName { get; init; }

    /// <summary>
    /// RGBA overlay color used to render the buff radius visualisation.
    /// </summary>
    public TEditColor? BuffColor { get; init; }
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
public sealed class BiomeVariantData
{
    /// <summary>
    /// Display name for the biome (e.g., "Normal", "Crimson", "Hallowed", "Corrupt").
    /// </summary>
    public string Name { get; init; } = "Default";

    /// <summary>
    /// UV offset to apply to the base frame UV for this biome variant [X, Y].
    /// </summary>
    public Vector2Short UvOffset { get; init; }
}

/// <summary>
/// Configuration for texture UV wrapping when tile variants exceed texture dimensions.
/// The WrapThreshold is computed at runtime from actual texture dimensions.
/// </summary>
public sealed class TextureWrapData
{
    /// <summary>
    /// Which axis to wrap on (U = horizontal, V = vertical).
    /// </summary>
    public TextureWrapAxis Axis { get; init; } = TextureWrapAxis.None;

    /// <summary>
    /// How much to offset the perpendicular axis per wrap (e.g., 36 pixels).
    /// </summary>
    public short OffsetIncrement { get; init; }

    /// <summary>
    /// Optional: only apply wrapping when V equals this value (e.g., 18 for type 185).
    /// </summary>
    public short? ConditionalV { get; init; }

    /// <summary>
    /// Runtime-computed wrap threshold from texture.Width (U-axis) or texture.Height (V-axis).
    /// Cached after texture loading for performance.
    /// </summary>
    public int WrapThreshold { get; init; }
}

[Flags]
public enum FramePlacement
{
    None = 0x00,

    Floor = 0x01,
    Surface = 0x02,
    Ceiling = 0x04,
    Left = 0x08,
    Right = 0x10,
    Float = 0x20,
    MustHaveAll = 0x40,

    Wall = Left | Right,

    FloorSurface = Floor | Surface,
    FloorCeiling = Floor | Ceiling,          // currently not encountered in Terraria
    FloorSurfaceCeiling = FloorSurface | Ceiling,   // currently not encountered in Terraria
    WallCeiling = Wall | Ceiling,          // currently not encountered in Terraria
    WallFloor = Wall | Floor,
    WallFloorCeiling = Wall | FloorCeiling,
    WallFloorSurface = Wall | FloorSurface,     // currently not encountered in Terraria

    AnySurface = WallFloorCeiling | Surface,        // currently not encountered in Terraria
    Any = AnySurface | Float,
    CFBoth = FloorCeiling | MustHaveAll,

    All = Any | MustHaveAll     // only used as a bitwise tautology/disjunction
}
