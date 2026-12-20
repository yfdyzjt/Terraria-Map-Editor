using System.IO;
using TEdit.Geometry;

namespace TEdit.Terraria;

public sealed record CritterAnchor(Vector2Int32 Position, int SaveId = default)
    : TileEntity(TileEntityType.CritterAnchor, Position, TileType.CritterAnchor, SaveId)
{
    public Item SingleItem { get; init; } = new(ItemType.Bunny, 0);

    internal static CritterAnchor LoadPayload(BinaryReader r, Vector2Int32 position, int saveId) =>
        new(position, saveId) { SingleItem = new Item((ItemType)r.ReadInt16(), 0) }; // aka itemtype

    private protected override void SavePayload(BinaryWriter bw, uint version)
    {
        bw.Write((short)SingleItem.Type); // aka item type
    }
}
