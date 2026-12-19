using System.Collections.Immutable;
using System.IO;

namespace TEdit.Terraria;

public sealed partial record TileEntity
{
    //data for this is a item frame
    public Item SingleItem { get; init; } = Item.Empty;

    public ImmutableArray<Item> Items { get; init; } = EmptySlots(EntityType);
    public ImmutableArray<Item> Dyes { get; init; } = EmptySlots(EntityType);

    private static ImmutableArray<Item> EmptySlots(TileEntityType type) => type switch
    {
        TileEntityType.DisplayDoll => DollSlots,
        TileEntityType.HatRack => HatSlots,
        _ => []
    };

    private void SaveStack(BinaryWriter w)
    {
        w.Write((short)SingleItem.Type);
        w.Write((byte)SingleItem.Prefix);
        w.Write((short)SingleItem.Stack);
    }

    private static Item LoadStack(BinaryReader r)
    {
        var type = (ItemType)r.ReadInt16();
        var prefix = (PrefixType)r.ReadByte();
        short stack = r.ReadInt16();
        return new Item(type, stack, prefix);
    }

    private static Item LoadSlot(BinaryReader r)
    {
        var item = LoadStack(r);
        return item.Stack == 0 && item.Type != ItemType.None ? Item.Empty : item;
    }
}
