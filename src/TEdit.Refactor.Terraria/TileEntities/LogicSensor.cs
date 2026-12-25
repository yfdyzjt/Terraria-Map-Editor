using TEdit.Geometry;

namespace TEdit.Refactor.Terraria;

public sealed class LogicSensor(Vector2Int32 position) : TileEntity(position)
{
    public byte LogicCheck { get; set; }
    public bool On { get; set; }

    public override LogicSensor Clone() => (LogicSensor)MemberwiseClone();
}
