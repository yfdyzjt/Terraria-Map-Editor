using TEdit.Geometry;

namespace TEdit.Terraria;

public sealed record LogicSensor(Vector2Int32 Position, int SaveId = default)
    : Entity(EntityType.LogicSensor, Position, TileType.LogicSensor, SaveId)
{
    //data for Logic Sensor
    public byte LogicCheck { get; init; }
    public bool On { get; init; }
}
