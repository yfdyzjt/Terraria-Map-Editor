using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using TEdit.Geometry;

namespace TEdit.Terraria;

public interface IReadOnlyTileMap
{
    Tile Get(Vector2Int32 p);
    bool TryGet(Vector2Int32 p, out Tile tile);
    IEnumerable<(Vector2Int32 Position, Tile Tile)> Enumerate(RectangleInt32 area);
    void CopyTo(RectangleInt32 area, Span<Tile> destination);
    Vector2Int32? GetAnchor(Vector2Int32 p);
}

public interface ITileMap : IReadOnlyTileMap
{
    void Set(Vector2Int32 p, Tile tile);
    void Patch(Vector2Int32 p, TilePatch patch);
    void Clear(Vector2Int32 p, TileLayers layers);
    void Write(RectangleInt32 area, ReadOnlySpan<Tile> source);
}

[StructLayout(LayoutKind.Explicit, Size = 16)]
public struct Tile : IEquatable<Tile>
{
    [FieldOffset(0)] private readonly ulong _blockWallFrame;
    [field: FieldOffset(0)] public TileType Block { get; set; }
    [field: FieldOffset(2)] public WallType Wall { get; set; }
    [field: FieldOffset(4)] public short U { get; set; }
    [field: FieldOffset(6)] public short V { get; set; }

    [FieldOffset(8)] private readonly uint _paintAndLiquid;
    [field: FieldOffset(8)] public PaintType BlockPaint { get; set; }
    [field: FieldOffset(9)] public PaintType WallPaint { get; set; }
    [field: FieldOffset(10)] public LiquidType LiquidType { get; set; }
    [field: FieldOffset(11)] public byte LiquidAmount { get; set; }
    [field: FieldOffset(12)] public BrickStyle BrickStyle { get; set; }
    [FieldOffset(14)] private TileFlags _flags;

    public bool Active { readonly get => Has(TileFlags.Active); set => Set(TileFlags.Active, value); }
    public bool WireRed { readonly get => Has(TileFlags.WireRed); set => Set(TileFlags.WireRed, value); }
    public bool WireGreen { readonly get => Has(TileFlags.WireGreen); set => Set(TileFlags.WireGreen, value); }
    public bool WireBlue { readonly get => Has(TileFlags.WireBlue); set => Set(TileFlags.WireBlue, value); }
    public bool WireYellow { readonly get => Has(TileFlags.WireYellow); set => Set(TileFlags.WireYellow, value); }
    public bool Actuator { readonly get => Has(TileFlags.Actuator); set => Set(TileFlags.Actuator, value); }
    public bool Actuated { readonly get => Has(TileFlags.Actuated); set => Set(TileFlags.Actuated, value); }
    public bool InvisibleBlock { readonly get => Has(TileFlags.InvisibleBlock); set => Set(TileFlags.InvisibleBlock, value); }
    public bool InvisibleWall { readonly get => Has(TileFlags.InvisibleWall); set => Set(TileFlags.InvisibleWall, value); }
    public bool FullBrightBlock { readonly get => Has(TileFlags.FullBrightBlock); set => Set(TileFlags.FullBrightBlock, value); }
    public bool FullBrightWall { readonly get => Has(TileFlags.FullBrightWall); set => Set(TileFlags.FullBrightWall, value); }
    public bool LegacyLit { readonly get => Has(TileFlags.LegacyLit); set => Set(TileFlags.LegacyLit, value); }

    private readonly bool Has(TileFlags flags) => (_flags & flags) != 0;
    private void Set(TileFlags flag, bool value) => _flags = value ? _flags | flag : _flags & ~flag;

    public readonly bool IsEmpty => !Has(TileFlags.Active | TileFlags.Actuator | TileFlags.Wires) && Wall == WallType.None && !HasLiquid;
    public readonly bool HasLiquid => LiquidAmount != 0 && LiquidType != LiquidType.None;
    public readonly bool HasWire => Has(TileFlags.Wires);
    public readonly bool HasMultipleWires
    {
        get
        {
            int wires = (int)(_flags & TileFlags.Wires);
            return (wires & (wires - 1)) != 0;
        }
    }

    public readonly Vector2Short GetUV() => new(U, V);

    public void SetFrame(short u, short v)
    {
        U = u;
        V = v;
    }

    public readonly bool Equals(Tile other) =>
        _blockWallFrame == other._blockWallFrame && _paintAndLiquid == other._paintAndLiquid &&
        BrickStyle == other.BrickStyle && ((_flags ^ other._flags) & ~TileFlags.LegacyLit) == 0;

    public override readonly bool Equals(object? obj) => obj is Tile other && Equals(other);
    public override readonly int GetHashCode() =>
        HashCode.Combine(_blockWallFrame, _paintAndLiquid, (byte)BrickStyle, (ushort)(_flags & ~TileFlags.LegacyLit));

    public static bool operator ==(Tile left, Tile right) => left.Equals(right);
    public static bool operator !=(Tile left, Tile right) => !left.Equals(right);

    /// <summary>Copies the foreground block, leaving walls, liquids, and wiring in place.</summary>
    public void CopyForegroundFrom(in Tile source)
    {
        Block = source.Block;
        U = source.U;
        V = source.V;
        BrickStyle = source.BrickStyle;
        BlockPaint = source.BlockPaint;
        _flags = (_flags & ~TileFlags.Foreground) | (source._flags & TileFlags.Foreground);
    }

    public void Clear(TileLayers layers)
    {
        if (layers == TileLayers.All)
        {
            this = default;
            return;
        }

        if ((layers & TileLayers.Block) != 0)
        {
            Block = TileType.Dirt;
            U = V = 0;
            BrickStyle = BrickStyle.Full;
            BlockPaint = PaintType.None;
            _flags &= ~(TileFlags.Foreground | TileFlags.Actuation);
        }
        if ((layers & TileLayers.Wall) != 0)
        {
            Wall = WallType.None;
            WallPaint = PaintType.None;
            _flags &= ~TileFlags.Wall;
        }
        if ((layers & TileLayers.Liquid) != 0)
        {
            LiquidAmount = 0;
            LiquidType = LiquidType.None;
        }
        if ((layers & TileLayers.Actuator) != 0) _flags &= ~TileFlags.Actuation;
        _flags &= ~(TileFlags)(layers & (TileLayers.Wires | TileLayers.LegacyLit));
    }

    public void Patch(in TilePatch patch)
    {
        if (patch.Block is TileType block)
        {
            if (patch.Active == false)
                throw new ArgumentException("Block cannot be combined with Active: false.", nameof(patch));

            if (!Active || Block != block) U = V = 0;
            Block = block;
            Active = true;
        }

        _flags = (_flags & ~patch.Mask) | patch.Values;
        if (patch.Wall is { } wall) Wall = wall;
        if (patch.U is { } u) U = u;
        if (patch.V is { } v) V = v;
        if (patch.BrickStyle is { } style) BrickStyle = style;
        if (patch.BlockPaint is { } blockPaint) BlockPaint = blockPaint;
        if (patch.WallPaint is { } wallPaint) WallPaint = wallPaint;
        if (patch.LiquidType is { } liquidType) LiquidType = liquidType;
        if (patch.LiquidAmount is { } amount) LiquidAmount = amount;

        TileLayers clear = TileLayers.None;
        if (patch.Active == false) clear |= TileLayers.Block;
        if (patch.Wall == WallType.None) clear |= TileLayers.Wall;
        if (patch.LiquidAmount == 0) clear |= TileLayers.Liquid;
        if (clear != TileLayers.None) Clear(clear);
    }
}
