#nullable enable
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using TEdit.Geometry;

namespace TEdit.Terraria;

public sealed record HatRack(Vector2Int32 Position, int SaveId = default)
    : TileEntity(TileEntityType.HatRack, Position, TileType.HatRack, SaveId)
{
    public ImmutableArray<Item> Items { get; init; } = HatSlots;
    public ImmutableArray<Item> Dyes { get; init; } = HatSlots;

    private static readonly ImmutableArray<Item> HatSlots = [Item.Empty, Item.Empty];

    internal static HatRack LoadPayload(BinaryReader r, Vector2Int32 position, int saveId)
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
        return new HatRack(position, saveId) { Items = [.. items], Dyes = [.. dyes] };
    }

    private protected override void SavePayload(BinaryWriter w, uint gameVersion) // hat rack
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
                SaveItem(w, Items[i]);
            }
        }
        for (int i = 0; i < numSlots; i++)
        {
            if (slots[i + 2])
            {
                SaveItem(w, Dyes[i]);
            }
        }
    }
}
