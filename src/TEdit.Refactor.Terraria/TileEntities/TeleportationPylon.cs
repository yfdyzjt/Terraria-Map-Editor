using TEdit.Geometry;

namespace TEdit.Refactor.Terraria;

public sealed class TeleportationPylon(Vector2Int32 position) : TileEntity(position)
{
    public override TeleportationPylon Clone() => (TeleportationPylon)MemberwiseClone();
}
