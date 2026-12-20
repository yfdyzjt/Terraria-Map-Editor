using System.IO;
using TEdit.Geometry;

namespace TEdit.Terraria;

public abstract record TileEntity
{
    private protected TileEntity(TileEntityType type, Vector2Int32 position, TileType block, int saveId = default)
    {
        Type = type;
        Position = position;
        Block = block;
        SaveId = saveId;
    }

    public int Id { get; init; }
    public TileEntityType Type { get; }
    public Vector2Int32 Position { get; init; }
    public TileType Block { get; internal init; }
    public int SaveId { get; init; }

    public static TileEntity? CreateForTile(in Tile tile, Vector2Int32 position, int saveId = default,
        Configuration? configuration = null)
    {
        if (!tile.Active) return null;

        var block = tile.Block;
        var info = (configuration ?? Configuration.Default).GetTile(block);
        if (info is { IsChest: true }) return new Chest(position, Block: block);
        if (info is { IsSign: true }) return new Sign(position, Block: block);
        if (block == TileType.WeightedPressurePlate) return new PressurePlate(position);
        if (info is not { IsTileEntity: true }) return null;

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

    public static TileEntity Load(BinaryReader r, uint version)
    {
        var type = (TileEntityType)r.ReadByte();
        int saveId = r.ReadInt32();
        var position = new Vector2Int32(r.ReadInt16(), r.ReadInt16());
        return type switch
        {
            TileEntityType.TrainingDummy => TrainingDummy.LoadPayload(r, position, saveId), //it is a dummy
            TileEntityType.ItemFrame => ItemFrame.LoadPayload(r, position, saveId), //it is a item frame
            TileEntityType.LogicSensor => LogicSensor.LoadPayload(r, position, saveId), //it is a logic sensor
            TileEntityType.DisplayDoll => DisplayDoll.LoadPayload(r, position, saveId, version), // display doll
            TileEntityType.WeaponRack => WeaponRack.LoadPayload(r, position, saveId), // weapons rack
            TileEntityType.HatRack => HatRack.LoadPayload(r, position, saveId), // hat rack
            TileEntityType.FoodPlatter => FoodPlatter.LoadPayload(r, position, saveId), // food platter
            TileEntityType.TeleportationPylon => TeleportationPylon.LoadPayload(r, position, saveId), // teleportation pylon
            TileEntityType.DeadCellsDisplayJar => DeadCellsDisplayJar.LoadPayload(r, position, saveId),
            TileEntityType.KiteAnchor => KiteAnchor.LoadPayload(r, position, saveId),
            TileEntityType.CritterAnchor => CritterAnchor.LoadPayload(r, position, saveId),
            _ => new Unknown(type, position, saveId)
        };
    }

    public virtual void Save(BinaryWriter bw, uint version)
    {
        bw.Write((byte)Type);
        bw.Write(SaveId);
        bw.Write((short)Position.X);
        bw.Write((short)Position.Y);
        SavePayload(bw, version);
    }

    private protected virtual void SavePayload(BinaryWriter bw, uint version) { }

    private sealed record Unknown(TileEntityType Type, Vector2Int32 Position, int SaveId)
        : TileEntity(Type, Position, default, SaveId);

    private protected static void SaveItem(BinaryWriter w, Item item)
    {
        w.Write((short)item.Type);
        w.Write((byte)item.Prefix);
        w.Write((short)item.Stack);
    }

    private protected static Item LoadItem(BinaryReader r)
    {
        var type = (ItemType)r.ReadInt16();
        var prefix = (PrefixType)r.ReadByte();
        short stack = r.ReadInt16();
        return new Item(type, stack, prefix);
    }

    private protected static Item LoadSlot(BinaryReader r)
    {
        var item = LoadItem(r);
        return item.Stack == 0 && item.Type != ItemType.None ? Item.Empty : item;
    }
}
