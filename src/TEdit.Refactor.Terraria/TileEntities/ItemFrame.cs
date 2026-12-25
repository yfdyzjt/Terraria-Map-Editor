using TEdit.Geometry;

namespace TEdit.Refactor.Terraria;

public sealed class ItemFrame(Vector2Int32 position) : TileEntity(position)
{
    public Item Item { get; set; }

    public override ItemFrame Clone() => (ItemFrame)MemberwiseClone();
}
