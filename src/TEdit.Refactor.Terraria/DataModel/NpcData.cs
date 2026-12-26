using System.Collections.Immutable;
using TEdit.Geometry;

namespace TEdit.Refactor.Terraria.DataModel;

public sealed class NpcData
{
    public NpcType Id { get; init; }
    public string Name { get; init; } = "UNKNOWN";
    public string? Key { get; init; }

    /// <summary>
    /// Source rectangle for the first frame of the NPC sprite sheet.
    /// Format: [x, y, width, height]. If not specified, uses full texture.
    /// </summary>
    public RectangleInt32 SourceRect { get; init; }

    /// <summary>
    /// Vertical tile offset for positioning. Positive moves down, negative moves up.
    /// </summary>
    public int TileOffsetY { get; init; }

    /// <summary>
    /// Ordered list of variant display names (index matches TownNpcVariationIndex).
    /// Null if the NPC has no variants.
    /// </summary>
    public ImmutableArray<string>? Variants { get; init; }

    /// <summary>
    /// Whether this NPC supports shimmer transformation.
    /// </summary>
    public bool CanShimmer { get; init; }
}
