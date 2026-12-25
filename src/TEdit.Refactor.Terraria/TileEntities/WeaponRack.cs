using TEdit.Geometry;

namespace TEdit.Refactor.Terraria;

public sealed class WeaponRack(Vector2Int32 position) : TileEntity(position)
{
    public Item Item { get; set; }

    public override WeaponRack Clone() => (WeaponRack)MemberwiseClone();
}
