using System.IO;
using TEdit.Geometry;

namespace TEdit.Terraria;

public sealed record LogicSensor(Vector2Int32 Position, int SaveId = default)
    : TileEntity(TileEntityType.LogicSensor, Position, TileType.LogicSensor, SaveId)
{
    //data for Logic Sensor
    public byte LogicCheck { get; init; }
    public bool On { get; init; }

    internal static LogicSensor LoadPayload(BinaryReader r, Vector2Int32 position, int saveId) =>
        new(position, saveId) { LogicCheck = r.ReadByte(), On = r.ReadBoolean() };

    private protected override void SavePayload(BinaryWriter bw, uint version) //it is a logic sensor
    {
        bw.Write(LogicCheck);
        bw.Write(On);
    }
}
