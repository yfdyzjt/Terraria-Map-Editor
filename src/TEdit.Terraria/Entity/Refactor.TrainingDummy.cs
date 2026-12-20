using TEdit.Geometry;

namespace TEdit.Terraria;

public sealed record TrainingDummy(Vector2Int32 Position, int SaveId = default)
    : Entity(EntityType.TrainingDummy, Position, TileType.TargetDummy, SaveId)
{
    //data for when this is a dummy
    public short Npc { get; init; } = -1;
}
