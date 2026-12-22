using System.Runtime.InteropServices;
using TEdit.Refactor.Terraria.Types;

namespace TEdit.Refactor.Terraria;

/// <summary>A single cell of world data. Rendering caches belong to the host.</summary>
/// <remarks>Values are independent; file versions and editing rules do not constrain storage.</remarks>
[StructLayout(LayoutKind.Explicit, Size = 16)]
public struct Tile : IEquatable<Tile>
{
    // Read-only views of bytes 0–7 and 8–11. Never compare the padding at byte 13.
    [FieldOffset(0)] private readonly ulong _blockWallFrame;
    [FieldOffset(8)] private readonly uint _paintAndLiquid;

    /// <summary>Block ID zero is dirt. Only <see cref="Active"/> indicates block presence.</summary>
    [field: FieldOffset(0)] public TileType Block { get; set; }
    [field: FieldOffset(2)] public WallType Wall { get; set; }
    [field: FieldOffset(4)] public short U { get; set; }
    [field: FieldOffset(6)] public short V { get; set; }
    [field: FieldOffset(8)] public PaintType BlockPaint { get; set; }
    [field: FieldOffset(9)] public PaintType WallPaint { get; set; }
    [field: FieldOffset(10)] public LiquidType LiquidType { get; set; }
    [field: FieldOffset(11)] public byte LiquidAmount { get; set; }
    [field: FieldOffset(12)] public BrickStyle BrickStyle { get; set; }

    // Byte 13 is reserved for alignment; these bits are not file headers.
    [FieldOffset(14)] private TileFlags _flags;

    public bool Active { readonly get => Has(TileFlags.Active); set => Set(TileFlags.Active, value); }
    public bool Actuator { readonly get => Has(TileFlags.Actuator); set => Set(TileFlags.Actuator, value); }
    /// <summary>Whether the block is actuated, independent of actuator presence.</summary>
    public bool Actuated { readonly get => Has(TileFlags.Actuated); set => Set(TileFlags.Actuated, value); }
    /// <summary>Historical light bit, not a rendering cache or a full-bright coating.</summary>
    public bool LegacyLit { readonly get => Has(TileFlags.LegacyLit); set => Set(TileFlags.LegacyLit, value); }
    public bool WireRed { readonly get => Has(TileFlags.WireRed); set => Set(TileFlags.WireRed, value); }
    public bool WireGreen { readonly get => Has(TileFlags.WireGreen); set => Set(TileFlags.WireGreen, value); }
    public bool WireBlue { readonly get => Has(TileFlags.WireBlue); set => Set(TileFlags.WireBlue, value); }
    public bool WireYellow { readonly get => Has(TileFlags.WireYellow); set => Set(TileFlags.WireYellow, value); }
    public bool InvisibleBlock { readonly get => Has(TileFlags.InvisibleBlock); set => Set(TileFlags.InvisibleBlock, value); }
    public bool InvisibleWall { readonly get => Has(TileFlags.InvisibleWall); set => Set(TileFlags.InvisibleWall, value); }
    public bool FullBrightBlock { readonly get => Has(TileFlags.FullBrightBlock); set => Set(TileFlags.FullBrightBlock, value); }
    public bool FullBrightWall { readonly get => Has(TileFlags.FullBrightWall); set => Set(TileFlags.FullBrightWall, value); }

    /// <summary>Compares all cell values, including the historical light bit.</summary>
    public readonly bool Equals(Tile other) =>
        _blockWallFrame == other._blockWallFrame &&
        _paintAndLiquid == other._paintAndLiquid &&
        BrickStyle == other.BrickStyle &&
        _flags == other._flags;

    public override readonly bool Equals(object? obj) => obj is Tile other && Equals(other);

    public override readonly int GetHashCode() =>
        HashCode.Combine(_blockWallFrame, _paintAndLiquid, (byte)BrickStyle, (ushort)_flags);

    private readonly bool Has(TileFlags bit) => (_flags & bit) != 0;

    private void Set(TileFlags bit, bool enabled)
    {
        if (enabled) _flags |= bit;
        else _flags &= ~bit;
    }

    public static bool operator ==(Tile left, Tile right) => left.Equals(right);
    public static bool operator !=(Tile left, Tile right) => !left.Equals(right);
}

/// <summary>Partial cell data. Null means unspecified, including for Boolean flags.</summary>
/// <remarks>Explicit zero and false are preserved without changing any other member.</remarks>
public readonly struct TilePatch
{
    private readonly TileFlags _specified;
    private readonly TileFlags _values;

    public TileType? Block { get; init; }
    public WallType? Wall { get; init; }
    public short? U { get; init; }
    public short? V { get; init; }
    public PaintType? BlockPaint { get; init; }
    public PaintType? WallPaint { get; init; }
    public LiquidType? LiquidType { get; init; }
    public byte? LiquidAmount { get; init; }
    public BrickStyle? BrickStyle { get; init; }

    public bool? Active { get => Get(TileFlags.Active); init => (_specified, _values) = With(TileFlags.Active, value); }
    public bool? Actuator { get => Get(TileFlags.Actuator); init => (_specified, _values) = With(TileFlags.Actuator, value); }
    public bool? Actuated { get => Get(TileFlags.Actuated); init => (_specified, _values) = With(TileFlags.Actuated, value); }
    public bool? InvisibleBlock { get => Get(TileFlags.InvisibleBlock); init => (_specified, _values) = With(TileFlags.InvisibleBlock, value); }
    public bool? WireRed { get => Get(TileFlags.WireRed); init => (_specified, _values) = With(TileFlags.WireRed, value); }
    public bool? WireGreen { get => Get(TileFlags.WireGreen); init => (_specified, _values) = With(TileFlags.WireGreen, value); }
    public bool? WireBlue { get => Get(TileFlags.WireBlue); init => (_specified, _values) = With(TileFlags.WireBlue, value); }
    public bool? WireYellow { get => Get(TileFlags.WireYellow); init => (_specified, _values) = With(TileFlags.WireYellow, value); }
    public bool? LegacyLit { get => Get(TileFlags.LegacyLit); init => (_specified, _values) = With(TileFlags.LegacyLit, value); }
    public bool? InvisibleWall { get => Get(TileFlags.InvisibleWall); init => (_specified, _values) = With(TileFlags.InvisibleWall, value); }
    public bool? FullBrightBlock { get => Get(TileFlags.FullBrightBlock); init => (_specified, _values) = With(TileFlags.FullBrightBlock, value); }
    public bool? FullBrightWall { get => Get(TileFlags.FullBrightWall); init => (_specified, _values) = With(TileFlags.FullBrightWall, value); }

    private bool? Get(TileFlags bit) => (_specified & bit) == 0 ? null : (_values & bit) != 0;

    private (TileFlags Specified, TileFlags Values) With(TileFlags bit, bool? value) =>
        (value.HasValue ? _specified | bit : _specified & ~bit,
         value == true ? _values | bit : _values & ~bit);
}

/// <summary>Selectable cell layers. A layer is not a stored cell flag.</summary>
[Flags]
public enum TileLayer : ushort
{
    None = 0,
    Block = 1 << 0,
    Wall = 1 << 1,
    Liquid = 1 << 2,
    Actuator = 1 << 3,
    WireRed = 1 << 4,
    WireGreen = 1 << 5,
    WireBlue = 1 << 6,
    WireYellow = 1 << 7,
    LegacyLit = 1 << 8,
    Wires = WireRed | WireGreen | WireBlue | WireYellow,
    All = Block | Wall | Liquid | Actuator | Wires | LegacyLit,
}

// Only wires and historical light have a one-to-one layer mapping.
[Flags]
internal enum TileFlags : ushort
{
    None = 0,
    Active = 1 << 0,
    Actuator = 1 << 1,
    Actuated = 1 << 2,
    InvisibleBlock = 1 << 3,
    WireRed = 1 << 4,
    WireGreen = 1 << 5,
    WireBlue = 1 << 6,
    WireYellow = 1 << 7,
    LegacyLit = 1 << 8,
    InvisibleWall = 1 << 9,
    FullBrightBlock = 1 << 10,
    FullBrightWall = 1 << 11,
    Wires = WireRed | WireGreen | WireBlue | WireYellow,
    Foreground = Active | InvisibleBlock | FullBrightBlock,
    Wall = InvisibleWall | FullBrightWall,
    Actuation = Actuator | Actuated,
}
