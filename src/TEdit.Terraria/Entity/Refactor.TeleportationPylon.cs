using TEdit.Geometry;

namespace TEdit.Terraria;

public sealed record TeleportationPylon(Vector2Int32 Position, int SaveId = default)
    : Entity(EntityType.TeleportationPylon, Position, TileType.TeleportationPylon, SaveId);
