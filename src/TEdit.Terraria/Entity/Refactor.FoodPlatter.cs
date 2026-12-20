using TEdit.Geometry;

namespace TEdit.Terraria;

public sealed record FoodPlatter(Vector2Int32 Position, int SaveId = default)
    : Entity(EntityType.FoodPlatter, Position, TileType.FoodPlatter, SaveId)
{
    public Item SingleItem { get; init; } = Item.Empty;
}
