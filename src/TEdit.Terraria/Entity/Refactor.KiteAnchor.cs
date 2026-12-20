using TEdit.Geometry;

namespace TEdit.Terraria;

public sealed record KiteAnchor(Vector2Int32 Position, int SaveId = default)
    : Entity(EntityType.KiteAnchor, Position, TileType.KiteAnchor, SaveId)
{
    public Item SingleItem { get; init; } = new(ItemType.KiteBunny, 0);
}
