using System.IO;
using TEdit.Geometry;

namespace TEdit.Terraria;

public sealed record ItemFrame(Vector2Int32 Position, int SaveId = default)
    : TileEntity(TileEntityType.ItemFrame, Position, TileType.ItemFrame, SaveId)
{
    //data for this is a item frame
    public Item SingleItem { get; init; } = Item.Empty;

    internal static ItemFrame LoadPayload(BinaryReader r, Vector2Int32 position, int saveId) =>
        new(position, saveId) { SingleItem = LoadItem(r) };

    private protected override void SavePayload(BinaryWriter bw, uint version) //it is a item frame
    {
        SaveItem(bw, SingleItem);
    }
}
