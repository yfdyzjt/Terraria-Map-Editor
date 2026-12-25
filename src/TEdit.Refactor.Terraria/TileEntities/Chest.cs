using TEdit.Geometry;

namespace TEdit.Refactor.Terraria;

public sealed class Chest(Vector2Int32 position, int slotCount = 40) : TileEntity(position)
{
    private readonly Item[] _items = slotCount >= 0
        ? new Item[slotCount]
        : throw new ArgumentOutOfRangeException(nameof(slotCount));

    public string Name { get; set; } = string.Empty;
    public Span<Item> Items => _items;

    public override Chest Clone()
    {
        var clone = new Chest(Position, _items.Length) { Name = Name };
        Items.CopyTo(clone.Items);
        return clone;
    }
}
