using TEdit.Geometry;

namespace TEdit.Refactor.Terraria;

public sealed class KiteAnchor(Vector2Int32 position) : TileEntity(position)
{
    public ItemType ItemType { get; set; } = ItemType.KiteBunny;

    public override KiteAnchor Clone() => (KiteAnchor)MemberwiseClone();
}
