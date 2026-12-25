using TEdit.Geometry;

namespace TEdit.Refactor.Terraria;

public sealed class CritterAnchor(Vector2Int32 position) : TileEntity(position)
{
    public ItemType ItemType { get; set; } = ItemType.Bunny;

    public override CritterAnchor Clone() => (CritterAnchor)MemberwiseClone();
}
