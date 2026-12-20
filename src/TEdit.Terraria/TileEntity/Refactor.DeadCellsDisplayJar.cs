using System.IO;
using TEdit.Geometry;

namespace TEdit.Terraria;

public sealed record DeadCellsDisplayJar(Vector2Int32 Position, int SaveId = default)
    : TileEntity(TileEntityType.DeadCellsDisplayJar, Position, TileType.DeadCellsDisplayJar, SaveId)
{
    public Item SingleItem { get; init; } = Item.Empty;

    internal static DeadCellsDisplayJar LoadPayload(BinaryReader r, Vector2Int32 position, int saveId) =>
        new(position, saveId) { SingleItem = LoadItem(r) };

    private protected override void SavePayload(BinaryWriter bw, uint version)
    {
        SaveItem(bw, SingleItem);
    }
}
