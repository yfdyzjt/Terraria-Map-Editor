using TEdit.Geometry;

namespace TEdit.Refactor.Terraria;

public sealed class FoodPlatter(Vector2Int32 position) : TileEntity(position)
{
    public Item Item { get; set; }

    public override FoodPlatter Clone() => (FoodPlatter)MemberwiseClone();
}
