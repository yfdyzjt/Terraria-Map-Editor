using TEdit.Geometry;

namespace TEdit.Terraria;

public sealed record CritterAnchor(Vector2Int32 Position, int SaveId = default)
    : Entity(EntityType.CritterAnchor, Position, TileType.CritterAnchor, SaveId)
{
    public Item SingleItem { get; init; } = new(ItemType.Bunny, 0);
}
