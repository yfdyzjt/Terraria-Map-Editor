using TEdit.Geometry;

namespace TEdit.Terraria;

public sealed record WeaponRack(Vector2Int32 Position, int SaveId = default)
    : Entity(EntityType.WeaponRack, Position, TileType.WeaponsRack2, SaveId)
{
    public Item SingleItem { get; init; } = Item.Empty;
}
