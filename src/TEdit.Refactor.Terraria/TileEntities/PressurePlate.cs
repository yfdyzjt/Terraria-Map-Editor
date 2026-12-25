using TEdit.Geometry;

namespace TEdit.Refactor.Terraria;

public sealed class PressurePlate(Vector2Int32 position) : TileEntity(position)
{
    public override PressurePlate Clone() => (PressurePlate)MemberwiseClone();
}
