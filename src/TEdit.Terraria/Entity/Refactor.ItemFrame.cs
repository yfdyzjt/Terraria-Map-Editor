using TEdit.Geometry;

namespace TEdit.Terraria;

public sealed record ItemFrame(Vector2Int32 Position, int SaveId = default)
    : Entity(EntityType.ItemFrame, Position, TileType.ItemFrame, SaveId)
{
    //data for this is a item frame
    public Item SingleItem { get; init; } = Item.Empty;
}
