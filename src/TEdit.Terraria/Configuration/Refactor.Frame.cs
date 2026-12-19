using System.Collections.Generic;
using TEdit.Common;
using TEdit.Geometry;
using TEdit.Terraria.Objects;

namespace TEdit.Terraria;

public sealed record FrameInfo
{
    public int Style { get; init; }
    public string? Variety { get; init; }
    public FrameAnchor Anchor { get; init; }
    public TEditColor Color { get; init; }
    public int Type { get; init; }
    public Vector2Short UV { get; init; }
    public Vector2Short Size { get; init; }  // Default to (0,0) so tile's FrameSize is used when not specified
    public string Name { get; init; } = "Default";

    /// <summary>
    /// Custom source rectangle [x, y, width, height] within the texture.
    /// When set, preview reads from this region instead of UV-based grid calculation.
    /// </summary>
    public IReadOnlyList<int>? SourceRect { get; init; }

    /// <summary>
    /// Pixel offset [x, y] for preview positioning relative to the tile anchor.
    /// </summary>
    public IReadOnlyList<short>? OffsetPx { get; init; }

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

    public FrameInfo() { }

    internal FrameInfo(FrameProperty source, int style)
    {
        Style = style;
        Variety = source.Variety;
        Anchor = source.Anchor;
        Color = source.Color;
        Type = source.Id;
        UV = source.UV;
        Size = source.Size;
        Name = source.Name;
        SourceRect = source.SourceRect?.AsReadOnly();
        OffsetPx = source.OffsetPx?.AsReadOnly();
        BuffRadius = source.BuffRadius;
        BuffName = source.BuffName;
        BuffColor = source.BuffColor;
    }
}
