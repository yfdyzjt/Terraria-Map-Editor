using System.IO;
using TEdit.Geometry;

namespace TEdit.Terraria;

public sealed record KiteAnchor(Vector2Int32 Position, int SaveId = default)
    : TileEntity(TileEntityType.KiteAnchor, Position, TileType.KiteAnchor, SaveId)
{
    public Item SingleItem { get; init; } = new(ItemType.KiteBunny, 0);

    internal static KiteAnchor LoadPayload(BinaryReader r, Vector2Int32 position, int saveId) =>
        new(position, saveId) { SingleItem = new Item((ItemType)r.ReadInt16(), 0) }; // aka itemtype

    private protected override void SavePayload(BinaryWriter bw, uint version)
    {
        bw.Write((short)SingleItem.Type); // aka item type
    }
}
