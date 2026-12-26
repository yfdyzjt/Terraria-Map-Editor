using System.Collections.Immutable;
using TEdit.Common;
using TEdit.Geometry;

namespace TEdit.Refactor.Terraria.DataModel;

public sealed class FrameData
{
    public string? Variety { get; init; }

    public FrameAnchor Anchor { get; init; } = FrameAnchor.None;
    public TEditColor Color { get; init; } = TEditColor.Transparent;
    public int Id { get; init; }
    public Vector2Short UV { get; init; } = Vector2Short.Zero;
    public Vector2Short Size { get; init; } = Vector2Short.Zero;  // Default to (0,0) so tile's FrameSize is used when not specified
    public string Name { get; init; } = "Default";

    /// <summary>
    /// Custom source rectangle [x, y, width, height] within the texture.
    /// When set, preview reads from this region instead of UV-based grid calculation.
    /// </summary>
    public ImmutableArray<int>? SourceRect { get; init; }

    /// <summary>
    /// Pixel offset [x, y] for preview positioning relative to the tile anchor.
    /// </summary>
    public ImmutableArray<short>? OffsetPx { get; init; }

    /// <summary>
    /// Half-width and half-height (in tiles) of the buff detection zone for this specific frame.
    /// Overrides tile-level BuffRadius when present.
    /// </summary>
    public Vector2Short? BuffRadius { get; init; }

    /// <summary>
    /// Display name of the buff granted by this frame variant.
    /// </summary>
    public string? BuffName { get; init; }

    /// <summary>
    /// RGBA overlay color used to render the buff radius visualisation.
    /// </summary>
    public TEditColor? BuffColor { get; init; }
}

public enum FrameAnchor
{
    None,
    Left,
    Right,
    Top,
    Bottom,
    Center
}
