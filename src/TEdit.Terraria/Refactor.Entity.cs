using System.Collections.Generic;
using TEdit.Geometry;

namespace TEdit.Terraria;

public interface IReadOnlyEntityCollection
{
    IEnumerable<Entity> Query(RectangleInt32 area, EntityType? type = null);
    Entity? Get(int id);
    Entity? GetEntity(Vector2Int32 p);
}

public interface IEntityCollection : IReadOnlyEntityCollection
{
    int Upsert(Entity entity);
    bool Remove(int id);
    void SetItem(int id, int slot, Item item);
}

public abstract record Entity
{
    private protected Entity(EntityType type, Vector2Int32 position, TileType block, int saveId = default)
    {
        Type = type;
        Position = position;
        Block = block;
        SaveId = saveId;
    }

    public int Id { get; init; }
    public EntityType Type { get; }
    public Vector2Int32 Position { get; init; }
    public TileType Block { get; internal init; }
    public int SaveId { get; init; }

    public static Entity? CreateForTile(in Tile tile, Vector2Int32 position, int saveId = default,
        Configuration? configuration = null)
    {
        if (!tile.Active) return null;

        var block = tile.Block;
        var info = (configuration ?? Configuration.Default).GetTile(block);
        if (info is { IsChest: true }) return new Chest(position, Block: block);
        if (info is { IsSign: true }) return new Sign(position, Block: block);
        if (block == TileType.WeightedPressurePlate) return new PressurePlate(position);
        if (info is not { IsEntity: true }) return null;

        return block switch
        {
            TileType.TargetDummy => new TrainingDummy(position, saveId),
            TileType.ItemFrame => new ItemFrame(position, saveId),
            TileType.LogicSensor => new LogicSensor(position, saveId) { LogicCheck = (byte)(tile.V / 18 + 1) },
            TileType.Mannequin or TileType.Womannequin or TileType.DisplayDoll => new DisplayDoll(position, saveId),
            TileType.WeaponsRack or TileType.WeaponsRack2 => new WeaponRack(position, saveId),
            TileType.HatRack => new HatRack(position, saveId),
            TileType.FoodPlatter => new FoodPlatter(position, saveId),
            TileType.TeleportationPylon => new TeleportationPylon(position, saveId),
            TileType.DeadCellsDisplayJar => new DeadCellsDisplayJar(position, saveId),
            TileType.CritterAnchor => new CritterAnchor(position, saveId),
            TileType.KiteAnchor => new KiteAnchor(position, saveId),
            _ => null,
        };
    }
}
