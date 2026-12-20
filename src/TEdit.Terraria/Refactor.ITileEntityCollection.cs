using System.Collections.Generic;
using TEdit.Geometry;

namespace TEdit.Terraria;

public interface IReadOnlyTileEntityCollection
{
    IEnumerable<TileEntity> Query(RectangleInt32 area, TileEntityType? type = null);
    TileEntity? Get(int id);
    Chest? GetChest(Vector2Int32 p);
    Sign? GetSign(Vector2Int32 p);
    TileEntity? GetTileEntity(Vector2Int32 p);
}

public interface ITileEntityCollection : IReadOnlyTileEntityCollection
{
    int Upsert(TileEntity entity);
    bool Remove(int id);
    void SetItem(int id, int slot, Item item);
}
