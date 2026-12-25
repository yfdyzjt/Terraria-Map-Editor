using TEdit.Geometry;

namespace TEdit.Refactor.Terraria;

public sealed class DisplayDoll(Vector2Int32 position) : TileEntity(position)
{
    private readonly Item[] _items = new Item[9];
    private readonly Item[] _dyes = new Item[9];
    private readonly Item[] _misc = new Item[1];

    public DisplayDollPoseType Pose { get; set; }
    public Span<Item> Items => _items;
    public Span<Item> Dyes => _dyes;
    public Span<Item> Misc => _misc;

    public override DisplayDoll Clone()
    {
        var clone = new DisplayDoll(Position) { Pose = Pose };
        Items.CopyTo(clone.Items);
        Dyes.CopyTo(clone.Dyes);
        Misc.CopyTo(clone.Misc);
        return clone;
    }
}
