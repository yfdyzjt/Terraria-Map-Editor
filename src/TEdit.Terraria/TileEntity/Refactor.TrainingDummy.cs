using System.IO;
using TEdit.Geometry;

namespace TEdit.Terraria;

public sealed record TrainingDummy(Vector2Int32 Position, int SaveId = default)
    : TileEntity(TileEntityType.TrainingDummy, Position, TileType.TargetDummy, SaveId)
{
    //data for when this is a dummy
    public short Npc { get; init; } = -1;

    internal static TrainingDummy LoadPayload(BinaryReader r, Vector2Int32 position, int saveId) =>
        new(position, saveId) { Npc = r.ReadInt16() };

    private protected override void SavePayload(BinaryWriter bw, uint version) //it is a dummy
    {
        bw.Write(Npc);
    }
}
