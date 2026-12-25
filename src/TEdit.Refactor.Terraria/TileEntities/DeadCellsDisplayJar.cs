using TEdit.Geometry;

namespace TEdit.Refactor.Terraria;

public sealed class DeadCellsDisplayJar(Vector2Int32 position) : TileEntity(position)
{
    public Item Item { get; set; }

    public override DeadCellsDisplayJar Clone() => (DeadCellsDisplayJar)MemberwiseClone();
}
