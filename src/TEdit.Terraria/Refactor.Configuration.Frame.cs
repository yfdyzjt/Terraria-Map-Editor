using System;
using System.Collections.Generic;
using System.Linq;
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
    public int Id { get; init; }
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
        Id = source.Id;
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

/// <summary>
/// Per-tile frame override matching TileProperty shape.
/// Stores user-configured frame data for mod tiles.
/// </summary>
public sealed record SpriteOverride
{
    public Vector2Short TextureGrid { get; init; } = new(16, 16);
    public Vector2Short FrameGap { get; init; } = new(2, 2);
    public TreeMode TreeMode { get; init; }
    public bool IsAnimated { get; init; }
    public IReadOnlyList<Vector2Short>? FrameSize { get; init; }
    public IReadOnlyList<FrameInfo>? Frames { get; init; }
}

public sealed partial class Configuration
{
    public IReadOnlyList<FrameInfo> GetFrames(ushort tileId) => GetTile(tileId)?.Frames ?? [];

    public FrameInfo? GetFrame(ushort tileId, short u, short v)
    {
        var tile = GetTile(tileId);
        if (tile?.Frames == null) return null;

        // Compare in world UV space — SpriteItem.UV values from tiles.json
        // are world UVs, and the incoming uv from tile data is also world UV.
        // Converting to render UV here would break wrapped sprites where
        // V > WrapThreshold (e.g., tile 93 lamps).
        foreach (var frame in tile.Frames)
        {
            var bounds = tile.Bounds(frame);
            if (u >= frame.UV.X && v >= frame.UV.Y && u < bounds.Right && v < bounds.Bottom)
                return frame;
        }
        return null;
    }

    public Configuration WithFrames(ushort tileId, IReadOnlyList<FrameInfo> frames)
    {
        var tile = GetTile(tileId) ?? throw new ArgumentOutOfRangeException(nameof(tileId));
        ArgumentNullException.ThrowIfNull(frames);
        if (frames.Count == 0) throw new ArgumentException("Expected at least one frame.", nameof(frames));
        for (int i = 0; i < frames.Count; i++)
        {
            var f = frames[i];
            if (f.Style != i || f.Size.X <= 0 || f.Size.Y <= 0)
                throw new ArgumentException("Invalid frame style or dimensions.", nameof(frames));
            var a = tile.Bounds(f);
            for (int j = 0; j < i; j++)
            {
                var previous = frames[j];
                var b = tile.Bounds(previous);
                if (f.UV.X < b.Right && f.UV.Y < b.Bottom && previous.UV.X < a.Right && previous.UV.Y < a.Bottom)
                    throw new ArgumentException("Overlapping frames.", nameof(frames));
            }
        }
        return Replace(tile with { Frames = CopyFrames(frames) });
    }

    public Configuration WithSpriteOverride(ushort tileId, SpriteOverride value)
    {
        var source = GetTile(tileId) ?? throw new ArgumentOutOfRangeException(nameof(tileId));
        ArgumentNullException.ThrowIfNull(value);
        return Replace(source with
        {
            TreeMode = value.TreeMode, IsAnimated = value.IsAnimated,
            TextureGrid = value.TextureGrid, FrameGap = value.FrameGap,
            FrameSize = value.FrameSize is { Count: > 0 } ? Snapshot(value.FrameSize) : source.FrameSize,
            Frames = value.Frames == null ? source.Frames : CopyFrames(value.Frames)
        });
    }

    private static IReadOnlyList<FrameInfo> CopyFrames(IReadOnlyList<FrameInfo> frames) =>
        Snapshot(frames.Select((frame, index) => frame with
        {
            Style = index,
            SourceRect = frame.SourceRect == null ? null : Snapshot(frame.SourceRect),
            OffsetPx = frame.OffsetPx == null ? null : Snapshot(frame.OffsetPx)
        }));

    private Configuration Replace(TileInfo tile)
    {
        var result = (Configuration)MemberwiseClone();
        result.Tiles = Snapshot(Tiles.Select(x => x.Id == tile.Id ? tile : x));
        result._tileById = new(_tileById) { [tile.Id] = tile };
        return result;
    }
}

public sealed partial record TileInfo
{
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
