#nullable enable
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using TEdit.Geometry;

namespace TEdit.Terraria;

public sealed record DisplayDoll(Vector2Int32 Position, int SaveId = default)
    : TileEntity(TileEntityType.DisplayDoll, Position, TileType.DisplayDoll, SaveId)
{
    public ImmutableArray<Item> Items { get; init; } = DollSlots;
    public ImmutableArray<Item> Dyes { get; init; } = DollSlots;

    private static readonly ImmutableArray<Item> DollSlots = [.. Enumerable.Repeat(Item.Empty, 9)];
    private static readonly ImmutableArray<Item> WeaponSlot = [Item.Empty];

    // display doll
    public ImmutableArray<Item> Misc { get; init; } = WeaponSlot;
    public DisplayDollPoseType Pose { get; init; }

    public Item? WeaponDye => Dyes.Length > 8 ? Dyes[8] : null;
    public Item? Weapon => Misc.Length > 0 ? Misc[0] : null;
    public Item? Mount => Items.Length > 8 ? Items[8] : null;

    internal static DisplayDoll LoadPayload(BinaryReader r, Vector2Int32 position, int saveId, uint version)
    {
        var itemSlots = (BitsByte)r.ReadByte();
        var dyeSlots = (BitsByte)r.ReadByte();

        var pose = default(DisplayDollPoseType);
        if (version >= 307)
            pose = (DisplayDollPoseType)r.ReadByte();

        BitsByte extraSlots = (BitsByte)(byte)0;
        if (version >= 308)
            extraSlots = (BitsByte)r.ReadByte();

        bool v311 = false;
        if (version == 311)
        {
            v311 = extraSlots[1];
            extraSlots[1] = false;
        }

        // Determine how many slots to process
        int maxSlots = (version >= 308) ? 9 : 8;

        var items = Enumerable.Repeat(Item.Empty, 9).ToArray();
        var dyes = Enumerable.Repeat(Item.Empty, 9).ToArray();
        var misc = Enumerable.Repeat(Item.Empty, 1).ToArray();

        // Read items - first 8 bits from itemSlots, 9th bit from extraSlots[1]
        for (int i = 0; i < maxSlots; i++)
        {
            bool hasItem = (i < 8) ? itemSlots[i] : extraSlots[1];
            if (hasItem)
            {
                items[i] = LoadSlot(r);
            }
        }

        // Read dyes - first 8 bits from dyeSlots, 9th bit from extraSlots[2]
        for (int i = 0; i < maxSlots; i++)
        {
            bool hasDye = (i < 8) ? dyeSlots[i] : extraSlots[2];
            if (hasDye)
            {
                dyes[i] = LoadSlot(r);
            }
        }

        // Read misc items (only in version 308+, extraSlots[0] is for Misc[0])
        for (int i = 0; i < misc.Length; i++)
        {
            if (extraSlots[i])
            {
                misc[i] = LoadSlot(r);
            }
        }

        // Version 311 special bug handling
        if (v311)
        {
            items[8] = LoadSlot(r);
        }
        return new DisplayDoll(position, saveId) { Pose = pose, Items = [.. items], Dyes = [.. dyes], Misc = [.. misc] };
    }

    private protected override void SavePayload(BinaryWriter w, uint gameVersion) // display doll
    {
        var itemSlots = new BitsByte();
        var dyeSlots = new BitsByte();

        // First 8 item slots
        for (int i = 0; i < 8; i++)
        {
            itemSlots[i] = Items[i]?.IsValid ?? false;
        }

        // First 8 dye slots
        for (int i = 0; i < 8; i++)
        {
            dyeSlots[i] = Dyes[i]?.IsValid ?? false;
        }

        // Write first two bytes (always present)
        w.Write((byte)itemSlots);
        w.Write((byte)dyeSlots);

        // Version 307+: write pose
        if (gameVersion >= 307)
        {
            w.Write((byte)Pose);
        }

        // Version 308+: write extra slots byte
        if (gameVersion >= 308)
        {
            var extraSlots = new BitsByte();
            extraSlots[0] = Misc[0]?.IsValid ?? false;  // Misc[0]
            extraSlots[1] = Items[8]?.IsValid ?? false; // 9th item slot
            extraSlots[2] = Dyes[8]?.IsValid ?? false;  // 9th dye slot

            w.Write((byte)extraSlots);
        }

        // Determine how many slots to write
        int maxSlots = (gameVersion >= 308) ? 9 : 8;

        // Write item data
        for (int i = 0; i < maxSlots; i++)
        {
            if (Items[i]?.IsValid ?? false)
            {
                SaveItem(w, Items[i]);
            }
        }

        // Write dye data
        for (int i = 0; i < maxSlots; i++)
        {
            if (Dyes[i]?.IsValid ?? false)
            {
                SaveItem(w, Dyes[i]);
            }
        }

        // Version 308+: write misc data
        if (gameVersion >= 308)
        {
            for (int i = 0; i < Misc.Length; i++)
            {
                if (Misc[i]?.IsValid ?? false)
                {
                    SaveItem(w, Misc[i]);
                }
            }
        }
    }
}
