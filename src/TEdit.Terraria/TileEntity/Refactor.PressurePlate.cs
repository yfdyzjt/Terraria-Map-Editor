using System.IO;
using TEdit.Geometry;

namespace TEdit.Terraria;

public sealed record PressurePlate(Vector2Int32 Position)
    : TileEntity(TileEntityType.PressurePlate, Position, TileType.WeightedPressurePlate)
{
    public new static PressurePlate Load(BinaryReader r, uint version = default) =>
        new(new Vector2Int32(r.ReadInt32(), r.ReadInt32()));

    public override void Save(BinaryWriter bw, uint version = default)
    {
        bw.Write(Position.X);
        bw.Write(Position.Y);
    }
}
