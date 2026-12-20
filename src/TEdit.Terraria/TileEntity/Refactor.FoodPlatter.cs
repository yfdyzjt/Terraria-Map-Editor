using System.IO;
using TEdit.Geometry;

namespace TEdit.Terraria;

public sealed record FoodPlatter(Vector2Int32 Position, int SaveId = default)
    : TileEntity(TileEntityType.FoodPlatter, Position, TileType.FoodPlatter, SaveId)
{
    public Item SingleItem { get; init; } = Item.Empty;

    internal static FoodPlatter LoadPayload(BinaryReader r, Vector2Int32 position, int saveId) =>
        new(position, saveId) { SingleItem = LoadItem(r) };

    private protected override void SavePayload(BinaryWriter bw, uint version) // food platter
    {
        SaveItem(bw, SingleItem);
    }
}
