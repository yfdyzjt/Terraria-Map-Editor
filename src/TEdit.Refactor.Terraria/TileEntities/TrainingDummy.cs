using TEdit.Geometry;

namespace TEdit.Refactor.Terraria;

public sealed class TrainingDummy(Vector2Int32 position) : TileEntity(position)
{
    public short Npc { get; set; } = -1;

    public override TrainingDummy Clone() => (TrainingDummy)MemberwiseClone();
}
