namespace TEdit.Terraria;

public readonly record struct TilePatch
{
    internal readonly TileFlags Mask;
    internal readonly TileFlags Values;

    public TileType? Block { get; init; }
    public WallType? Wall { get; init; }
    public short? U { get; init; }
    public short? V { get; init; }
    public BrickStyle? BrickStyle { get; init; }
    public PaintType? BlockPaint { get; init; }
    public PaintType? WallPaint { get; init; }
    public LiquidType? LiquidType { get; init; }
    public byte? LiquidAmount { get; init; }

    public bool? Active { get => Get(TileFlags.Active); init => (Mask, Values) = With(TileFlags.Active, value); }
    public bool? WireRed { get => Get(TileFlags.WireRed); init => (Mask, Values) = With(TileFlags.WireRed, value); }
    public bool? WireGreen { get => Get(TileFlags.WireGreen); init => (Mask, Values) = With(TileFlags.WireGreen, value); }
    public bool? WireBlue { get => Get(TileFlags.WireBlue); init => (Mask, Values) = With(TileFlags.WireBlue, value); }
    public bool? WireYellow { get => Get(TileFlags.WireYellow); init => (Mask, Values) = With(TileFlags.WireYellow, value); }
    public bool? Actuator { get => Get(TileFlags.Actuator); init => (Mask, Values) = With(TileFlags.Actuator, value); }
    public bool? Actuated { get => Get(TileFlags.Actuated); init => (Mask, Values) = With(TileFlags.Actuated, value); }
    public bool? InvisibleBlock { get => Get(TileFlags.InvisibleBlock); init => (Mask, Values) = With(TileFlags.InvisibleBlock, value); }
    public bool? InvisibleWall { get => Get(TileFlags.InvisibleWall); init => (Mask, Values) = With(TileFlags.InvisibleWall, value); }
    public bool? FullBrightBlock { get => Get(TileFlags.FullBrightBlock); init => (Mask, Values) = With(TileFlags.FullBrightBlock, value); }
    public bool? FullBrightWall { get => Get(TileFlags.FullBrightWall); init => (Mask, Values) = With(TileFlags.FullBrightWall, value); }
    public bool? LegacyLit { get => Get(TileFlags.LegacyLit); init => (Mask, Values) = With(TileFlags.LegacyLit, value); }

    public TilePatch(
        bool? Active = null,
        TileType? Block = null,
        WallType? Wall = null,
        short? U = null,
        short? V = null,
        BrickStyle? BrickStyle = null,
        PaintType? BlockPaint = null,
        PaintType? WallPaint = null,
        LiquidType? LiquidType = null,
        byte? LiquidAmount = null,
        bool? WireRed = null,
        bool? WireGreen = null,
        bool? WireBlue = null,
        bool? WireYellow = null,
        bool? Actuator = null,
        bool? Actuated = null,
        bool? InvisibleBlock = null,
        bool? InvisibleWall = null,
        bool? FullBrightBlock = null,
        bool? FullBrightWall = null,
        bool? LegacyLit = null)
    {
        this.Active = Active;
        this.Block = Block;
        this.Wall = Wall;
        this.U = U;
        this.V = V;
        this.BrickStyle = BrickStyle;
        this.BlockPaint = BlockPaint;
        this.WallPaint = WallPaint;
        this.LiquidType = LiquidType;
        this.LiquidAmount = LiquidAmount;
        this.WireRed = WireRed;
        this.WireGreen = WireGreen;
        this.WireBlue = WireBlue;
        this.WireYellow = WireYellow;
        this.Actuator = Actuator;
        this.Actuated = Actuated;
        this.InvisibleBlock = InvisibleBlock;
        this.InvisibleWall = InvisibleWall;
        this.FullBrightBlock = FullBrightBlock;
        this.FullBrightWall = FullBrightWall;
        this.LegacyLit = LegacyLit;
    }

    private bool? Get(TileFlags flag) => (Mask & flag) == 0 ? null : (Values & flag) != 0;

    private (TileFlags, TileFlags) With(TileFlags flag, bool? value) =>
        (value.HasValue ? Mask | flag : Mask & ~flag, value == true ? Values | flag : Values & ~flag);
}
