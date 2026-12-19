using TEdit.Geometry;

namespace TEdit.Terraria;

public abstract record Entity
{
    public int Id { get; init; }
    public abstract EntityType Type { get; }

    public static Entity? CreateForTile(in Tile tile, Vector2Int32 position,
        Configuration? configuration = null, int saveId = default)
    {
        var info = tile.Active ? (configuration ?? Configuration.Default).GetTile(tile.Block) : null;
        return info switch
        {
            { IsChest: true } => new Chest(position),
            { IsSign: true } => new Sign(position),
            { IsTileEntity: true } => TileEntity.CreateForTile(tile, position, saveId),
            _ => null
        };
    }
}
