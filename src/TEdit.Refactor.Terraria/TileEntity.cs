using TEdit.Geometry;

namespace TEdit.Refactor.Terraria;

public abstract class TileEntity(Vector2Int32 position)
{
    public Vector2Int32 Position { get; internal set; } = position;

    public abstract TileEntity Clone();
}
