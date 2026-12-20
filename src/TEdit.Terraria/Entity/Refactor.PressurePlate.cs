using TEdit.Geometry;

namespace TEdit.Terraria;

public sealed record PressurePlate(Vector2Int32 Position)
    : Entity(EntityType.PressurePlate, Position, TileType.WeightedPressurePlate);
