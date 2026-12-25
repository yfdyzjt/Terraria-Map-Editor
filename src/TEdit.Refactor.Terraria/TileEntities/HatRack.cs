using TEdit.Geometry;

namespace TEdit.Refactor.Terraria;

public sealed class HatRack(Vector2Int32 position) : TileEntity(position)
{
    private readonly Item[] _items = new Item[2];
    private readonly Item[] _dyes = new Item[2];

    public Span<Item> Items => _items;
    public Span<Item> Dyes => _dyes;

    public override HatRack Clone()
    {
        var clone = new HatRack(Position);
        Items.CopyTo(clone.Items);
        Dyes.CopyTo(clone.Dyes);
        return clone;
    }
}
