using System.Collections.Generic;
using TEdit.Geometry;

namespace TEdit.Terraria;

public interface IReadOnlyEntityCollection
{
    IEnumerable<Entity> Query(RectangleInt32 area, EntityType? type = null);
    Entity? Get(int id);
    Chest? GetChest(Vector2Int32 p);
    Sign? GetSign(Vector2Int32 p);
    TileEntity? GetTileEntity(Vector2Int32 p);
}

public interface IEntityCollection : IReadOnlyEntityCollection
{
    int Upsert(Entity entity);
    bool Remove(int id);
    void SetItem(int id, int slot, Item item);
    void SetHome(int npc, Vector2Int32? home);
}
