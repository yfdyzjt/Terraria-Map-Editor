using System.Collections.Immutable;
using System.IO;
using System.Linq;
using TEdit.Geometry;

namespace TEdit.Terraria;

public sealed partial record Chest(Vector2Int32 Position, string Name = "", TileType Block = TileType.Containers)
    : TileEntity(TileEntityType.Chest, Position, Block)
{
    public const int LegacyMaxItems = 40;
    public const int LegacyLimit = 1000;
    private static readonly ImmutableArray<Item> EmptySlots = [.. Enumerable.Repeat(Item.Empty, LegacyMaxItems)];

    public int Style { get; init; }
    public int SlotCount { get; init; } = LegacyMaxItems;
    public ImmutableArray<Item> Items { get; init; } = EmptySlots;

    public new static Chest Load(BinaryReader r, uint version) => Load(r, version, LegacyMaxItems);

    public static Chest Load(BinaryReader r, uint version, int slotCount)
    {
        var position = new Vector2Int32(r.ReadInt32(), r.ReadInt32());
        string name = r.ReadString();

        if (version >= 294)
        {
            slotCount = r.ReadInt32();
        }

        // ensure Items collection has enough slots for MaxItems
        var items = EmptySlots.ToBuilder();
        while (items.Count < slotCount)
        {
            items.Add(Item.Empty);
        }

        // read items in chest
        for (int slot = 0; slot < slotCount; slot++)
        {
            items[slot] = LoadChestSlot(r);
        }

        return new Chest(position, name) { SlotCount = slotCount, Items = items.ToImmutable() };
    }

    public override void Save(BinaryWriter bw, uint version) => Save(bw, version, preserveAll: false);

    public void Save(BinaryWriter bw, uint version, bool preserveAll)
    {
        int maxItemId = preserveAll ? int.MaxValue : (int)Configuration.Default.ResolveVersion(version).MaxItemType;
        bw.Write(Position.X);
        bw.Write(Position.Y);
        bw.Write(Name ?? string.Empty);

        int itemCount = version >= 294 ? SlotCount : LegacyMaxItems;

        if (version >= 294)
        {
            bw.Write(SlotCount);
        }

        for (int slot = 0; slot < itemCount; slot++)
        {
            SaveChestSlot(bw, Items[slot], maxItemId);
        }
    }

    private static Item LoadChestSlot(BinaryReader r)
    {
        var stackSize = r.ReadInt16();

        if (stackSize > 0)
        {
            int id = r.ReadInt32();
            byte prefix = r.ReadByte();
            return new Item((ItemType)id, stackSize, (PrefixType)prefix).WithStack(stackSize);
        }
        return Item.Empty;
    }

    private static void SaveChestSlot(BinaryWriter bw, Item? item, int maxItemId)
    {
        // check if target version allows item.
        if (item != null && (int)item.Type <= maxItemId)
        {
            bw.Write((short)item.Stack);
            if (item.Stack > 0)
            {
                bw.Write((int)item.Type);
                bw.Write((byte)item.Prefix);
            }
        }
        else
        {
            bw.Write((short)0);
        }
    }
}
