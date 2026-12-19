#nullable enable
using System.Collections.Immutable;
using System.IO;
using System.Linq;

namespace TEdit.Terraria;

public sealed partial record TileEntity
{
    private static readonly ImmutableArray<Item> HatSlots = [Item.Empty, Item.Empty];

    private TileEntity LoadHatRack(BinaryReader r)
    {
        byte numSlots = 2;
        var slots = (BitsByte)r.ReadByte();
        var items = Enumerable.Repeat(Item.Empty, numSlots).ToArray();
        var dyes = Enumerable.Repeat(Item.Empty, numSlots).ToArray();
        for (int i = 0; i < numSlots; i++)
        {
            if (slots[i])
            {
                items[i] = LoadSlot(r);
            }
        }
        for (int i = 0; i < numSlots; i++)
        {
            if (slots[i + 2])
            {
                dyes[i] = LoadSlot(r);
            }
        }
        return this with { Items = [.. items], Dyes = [.. dyes] };
    }

    private void SaveHatRack(BinaryWriter w)
    {
        byte numSlots = 2;
        var slots = new BitsByte();
        for (int i = 0; i < numSlots; i++)
        {
            slots[i] = Items[i]?.IsValid ?? false;
        }
        for (int i = 0; i < numSlots; i++)
        {
            slots[i + 2] = Dyes[i]?.IsValid ?? false;
        }

        w.Write((byte)slots);

        for (int i = 0; i < numSlots; i++)
        {
            if (slots[i])
            {
                w.Write((short)Items[i].Type);
                w.Write((byte)Items[i].Prefix);
                w.Write((short)Items[i].Stack);
            }
        }
        for (int i = 0; i < numSlots; i++)
        {
            if (slots[i + 2])
            {
                w.Write((short)Dyes[i].Type);
                w.Write((byte)Dyes[i].Prefix);
                w.Write((short)Dyes[i].Stack);
            }
        }
    }
}
