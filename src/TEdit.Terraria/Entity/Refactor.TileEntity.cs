#nullable enable
using System.IO;
using TEdit.Geometry;

namespace TEdit.Terraria;

public sealed partial record TileEntity(TileEntityType EntityType, Vector2Int32 Position, int SaveId = default) : Entity
{
    public override EntityType Type => TEdit.Terraria.EntityType.TileEntity;

    //data for when this is a dummy
    public short Npc { get; init; }

    //data for Logic Sensor
    public byte LogicCheck { get; init; }
    public bool On { get; init; }

    public TileType Block
    {
        get
        {
            switch (EntityType)
            {
                case TileEntityType.TrainingDummy:
                    return TileType.TargetDummy;
                case TileEntityType.ItemFrame:
                    return TileType.ItemFrame;
                case TileEntityType.LogicSensor:
                    return TileType.LogicSensor;
                case TileEntityType.DisplayDoll:
                    return TileType.DisplayDoll;
                case TileEntityType.WeaponRack:
                    return TileType.WeaponsRack2;
                case TileEntityType.HatRack:
                    return TileType.HatRack;
                case TileEntityType.FoodPlatter:
                    return TileType.FoodPlatter;
                case TileEntityType.TeleportationPylon:
                    return TileType.TeleportationPylon;
                case TileEntityType.DeadCellsDisplayJar:
                    return TileType.DeadCellsDisplayJar;
                case TileEntityType.KiteAnchor:
                    return TileType.KiteAnchor;
                case TileEntityType.CritterAnchor:
                    return TileType.CritterAnchor;
                default:
                    return 0;
            }
        }
    }

    public static TileEntity? CreateForTile(in Tile tile, Vector2Int32 position, int saveId = default)
    {
        return (object)tile.Block switch
        {
            TileType.TargetDummy => new(TileEntityType.TrainingDummy, position, saveId) { Npc = -1 },
            TileType.ItemFrame => new(TileEntityType.ItemFrame, position, saveId),
            TileType.LogicSensor => new(TileEntityType.LogicSensor, position, saveId) { LogicCheck = (byte)(tile.V / 18 + 1) },
            TileType.Mannequin or TileType.Womannequin or TileType.DisplayDoll => new(TileEntityType.DisplayDoll, position, saveId),
            TileType.WeaponsRack or TileType.WeaponsRack2 => new(TileEntityType.WeaponRack, position, saveId),
            TileType.HatRack => new(TileEntityType.HatRack, position, saveId),
            TileType.FoodPlatter => new(TileEntityType.FoodPlatter, position, saveId),
            TileType.TeleportationPylon => new(TileEntityType.TeleportationPylon, position, saveId),
            TileType.DeadCellsDisplayJar => new(TileEntityType.DeadCellsDisplayJar, position, saveId),
            TileType.CritterAnchor => new(TileEntityType.CritterAnchor, position, saveId) { SingleItem = new Item(ItemType.Bunny, 0) },
            TileType.KiteAnchor => new(TileEntityType.KiteAnchor, position, saveId) { SingleItem = new Item(ItemType.KiteBunny, 0) },
            _ => null,
        };
    }

    public void Save(BinaryWriter bw, uint version)
    {
        bw.Write((byte)EntityType);
        bw.Write(SaveId);
        bw.Write((short)Position.X);
        bw.Write((short)Position.Y);
        switch (EntityType)
        {
            case TileEntityType.TrainingDummy: //it is a dummy
                bw.Write(Npc);
                break;
            case TileEntityType.ItemFrame: //it is a item frame
                SaveStack(bw);
                break;
            case TileEntityType.LogicSensor: //it is a logic sensor
                bw.Write(LogicCheck);
                bw.Write(On);
                break;
            case TileEntityType.DisplayDoll: // display doll
                SaveDisplayDoll(bw, version);
                break;
            case TileEntityType.WeaponRack: // weapons rack
                SaveStack(bw);
                break;
            case TileEntityType.HatRack: // hat rack
                SaveHatRack(bw);
                break;
            case TileEntityType.FoodPlatter: // food platter
                SaveStack(bw);
                break;
            case TileEntityType.TeleportationPylon: // teleportation pylon
                break;
            case TileEntityType.DeadCellsDisplayJar:
                SaveStack(bw);
                break;
            case TileEntityType.CritterAnchor:
            case TileEntityType.KiteAnchor:
                bw.Write((short)SingleItem.Type); // aka item type
                break;
        }
    }

    public static TileEntity Load(BinaryReader r, uint version)
    {
        var type = (TileEntityType)r.ReadByte();
        int saveId = r.ReadInt32();
        var position = new Vector2Int32(r.ReadInt16(), r.ReadInt16());
        var entity = new TileEntity(type, position, saveId);
        switch (type)
        {
            case TileEntityType.TrainingDummy: //it is a dummy
                entity = entity with { Npc = r.ReadInt16() };
                break;
            case TileEntityType.ItemFrame: //it is a item frame
                entity = entity with { SingleItem = LoadStack(r) };
                break;
            case TileEntityType.LogicSensor: //it is a logic sensor
                entity = entity with { LogicCheck = r.ReadByte(), On = r.ReadBoolean() };
                break;
            case TileEntityType.DisplayDoll: // display doll
                entity = entity.LoadDisplayDoll(r, version);
                break;
            case TileEntityType.WeaponRack: // weapons rack
                entity = entity with { SingleItem = LoadStack(r) };
                break;
            case TileEntityType.HatRack: // hat rack
                entity = entity.LoadHatRack(r);
                break;
            case TileEntityType.FoodPlatter: // food platter
                entity = entity with { SingleItem = LoadStack(r) };
                break;
            case TileEntityType.TeleportationPylon: // teleportation pylon
                break;
            case TileEntityType.DeadCellsDisplayJar:
                entity = entity with { SingleItem = LoadStack(r) };
                break;
            case TileEntityType.CritterAnchor:
            case TileEntityType.KiteAnchor:
                entity = entity with { SingleItem = new Item((ItemType)r.ReadInt16(), 0) }; // aka itemtype
                break;
        }
        return entity;
    }
}
