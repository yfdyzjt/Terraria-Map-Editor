using TEdit.Geometry;

namespace TEdit.Terraria;

public sealed record DeadCellsDisplayJar(Vector2Int32 Position, int SaveId = default)
    : Entity(EntityType.DeadCellsDisplayJar, Position, TileType.DeadCellsDisplayJar, SaveId)
{
    public Item SingleItem { get; init; } = Item.Empty;
}
