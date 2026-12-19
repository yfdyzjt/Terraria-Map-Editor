using System;

namespace TEdit.Terraria;

[Flags]
public enum TileLayers : ushort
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
    Wires = WireRed | WireGreen | WireBlue | WireYellow,
    LegacyLit = 1 << 8,
    All = Block | Wall | Liquid | Actuator | Wires | LegacyLit
}

[Flags]
internal enum TileFlags : ushort
{
    Active = 1 << 0,
    Actuator = 1 << 1,
    Actuated = 1 << 2,
    InvisibleBlock = 1 << 3,
    WireRed = TileLayers.WireRed,
    WireGreen = TileLayers.WireGreen,
    WireBlue = TileLayers.WireBlue,
    WireYellow = TileLayers.WireYellow,
    Wires = TileLayers.Wires,
    LegacyLit = TileLayers.LegacyLit,
    InvisibleWall = 1 << 9,
    FullBrightBlock = 1 << 10,
    FullBrightWall = 1 << 11,
    Foreground = Active | InvisibleBlock | FullBrightBlock,
    Wall = InvisibleWall | FullBrightWall,
    Actuation = Actuator | Actuated
}
