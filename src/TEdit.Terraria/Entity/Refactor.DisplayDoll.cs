#nullable enable
using System.Collections.Immutable;
using System.Linq;
using TEdit.Geometry;

namespace TEdit.Terraria;

public sealed record DisplayDoll(Vector2Int32 Position, int SaveId = default)
    : Entity(EntityType.DisplayDoll, Position, TileType.DisplayDoll, SaveId)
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
}
