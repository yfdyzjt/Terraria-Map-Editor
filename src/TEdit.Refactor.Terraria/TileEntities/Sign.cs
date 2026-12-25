using TEdit.Geometry;

namespace TEdit.Refactor.Terraria;

public sealed class Sign(Vector2Int32 position) : TileEntity(position)
{
    public string Text { get; set; } = string.Empty;

    public override Sign Clone() => (Sign)MemberwiseClone();
}
